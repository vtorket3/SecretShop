
(() => {
    const artifact = document.getElementById("artifactObject");
    const surface = document.getElementById("deskSurface");
    const mat = document.getElementById("inspectionMat");
    const inspectForm = document.getElementById("inspectForm");
    const toolInput = document.getElementById("toolId");
    const feedback = document.getElementById("toolFeedback");
    const tools = Array.from(document.querySelectorAll(".tool-card[data-tool-id]"));

    if (!artifact || !surface || !mat || !inspectForm || !toolInput) return;

    const validTools = new Set(["magnifier", "uv", "scales", "catalog"]);
    const dragThreshold = 7;
    let dragState = null;
    let dragGhost = null;
    let suppressNextClick = false;

    function setFeedback(message) {
        if (feedback) feedback.textContent = message;
    }

    function submitInspection(toolId) {
        if (!validTools.has(toolId)) {
            setFeedback("Неизвестный инструмент.");
            return;
        }

        toolInput.value = toolId;
        setFeedback("Проводится экспертиза…");

 
        if (typeof inspectForm.requestSubmit === "function") {
            inspectForm.requestSubmit();
        } else {
            inspectForm.submit();
        }
    }

    function clearToolHighlights() {
        tools.forEach(tool => tool.classList.remove("is-over"));
        artifact.classList.remove("is-drop-target");
        mat.classList.remove("is-over");
    }

    function setArtifactOnMat() {
        mat.appendChild(artifact);
        artifact.classList.remove("is-placed-on-desk");
        artifact.classList.add("is-on-mat");
        artifact.style.position = "relative";
        artifact.style.left = "auto";
        artifact.style.top = "auto";
        artifact.style.width = "min(230px, 100%)";
        artifact.style.minHeight = "170px";
        artifact.style.transform = "rotate(0deg)";
        mat.classList.add("has-artifact");
        setFeedback("Предмет размещён на экспертной подложке.");
    }

    function setArtifactOnDesk(clientX, clientY) {
        const surfaceRect = surface.getBoundingClientRect();
        surface.appendChild(artifact);
        artifact.classList.remove("is-on-mat");
        artifact.classList.add("is-placed-on-desk");
        mat.classList.remove("has-artifact");

        artifact.style.position = "absolute";
        artifact.style.width = "230px";
        artifact.style.minHeight = "190px";
        artifact.style.transform = "rotate(-2deg)";

        const width = artifact.offsetWidth;
        const height = artifact.offsetHeight;
        const maxLeft = Math.max(12, surface.clientWidth - width - 18);
        const maxTop = Math.max(12, surface.clientHeight - height - 18);
        const left = clientX - surfaceRect.left - width / 2;
        const top = clientY - surfaceRect.top - height / 2;

        artifact.style.left = `${Math.max(12, Math.min(left, maxLeft))}px`;
        artifact.style.top = `${Math.max(12, Math.min(top, maxTop))}px`;
        setFeedback("Предмет перемещён на рабочем столе.");
    }

    function createGhost(source, x, y, offsetX, offsetY) {
        const rect = source.getBoundingClientRect();
        dragGhost = source.cloneNode(true);
        dragGhost.removeAttribute("id");
        dragGhost.classList.add("drag-ghost");
        dragGhost.classList.remove("is-dragging", "is-over", "is-drop-target");
        dragGhost.style.width = `${rect.width}px`;
        dragGhost.style.height = `${rect.height}px`;
        dragGhost.style.left = `${x - offsetX}px`;
        dragGhost.style.top = `${y - offsetY}px`;
        dragGhost.setAttribute("aria-hidden", "true");
        document.body.appendChild(dragGhost);
        source.classList.add("is-dragging");
    }

    function moveGhost(x, y) {
        if (!dragGhost || !dragState) return;
        dragGhost.style.left = `${x - dragState.offsetX}px`;
        dragGhost.style.top = `${y - dragState.offsetY}px`;
    }

    function getDropTargets(x, y) {
        const element = document.elementFromPoint(x, y);
        if (!element) return {};
        return {
            tool: element.closest(".tool-card[data-tool-id]"),
            artifact: element.closest("#artifactObject"),
            mat: element.closest("#inspectionMat"),
            surface: element.closest("#deskSurface")
        };
    }

    function cleanDrag() {
        if (dragState && dragState.source) {
            dragState.source.classList.remove("is-dragging", "is-drop-target");
        }
        if (dragGhost) {
            dragGhost.remove();
            dragGhost = null;
        }
        clearToolHighlights();
        document.body.classList.remove("pawnshop-dragging");
        dragState = null;
    }

    function onPointerDown(event) {
        if (event.button !== undefined && event.button !== 0) return;

        const tool = event.target.closest(".tool-card[data-tool-id]");
        const draggedArtifact = event.target.closest("#artifactObject");
        const source = tool || draggedArtifact;
        if (!source) return;


        event.preventDefault();
        const rect = source.getBoundingClientRect();

        dragState = {
            source,
            type: tool ? "tool" : "artifact",
            toolId: tool ? tool.dataset.toolId : "",
            startX: event.clientX,
            startY: event.clientY,
            offsetX: event.clientX - rect.left,
            offsetY: event.clientY - rect.top,
            moved: false
        };

        document.addEventListener("pointermove", onPointerMove, { passive: false });
        document.addEventListener("pointerup", onPointerUp, { once: true });
        document.addEventListener("pointercancel", onPointerCancel, { once: true });
    }

    function onPointerMove(event) {
        if (!dragState) return;

        const dx = event.clientX - dragState.startX;
        const dy = event.clientY - dragState.startY;
        if (!dragState.moved && Math.hypot(dx, dy) >= dragThreshold) {
            dragState.moved = true;
            createGhost(dragState.source, event.clientX, event.clientY,
                dragState.offsetX, dragState.offsetY);
            document.body.classList.add("pawnshop-dragging");
        }

        if (!dragState.moved) return;
        event.preventDefault();
        moveGhost(event.clientX, event.clientY);

        clearToolHighlights();
        const targets = getDropTargets(event.clientX, event.clientY);
        if (dragState.type === "artifact" && targets.tool) {
            targets.tool.classList.add("is-over");
        } else if (dragState.type === "artifact" && targets.mat) {
            targets.mat.classList.add("is-over");
        } else if (dragState.type === "tool" && targets.artifact) {
            artifact.classList.add("is-drop-target");
        }
    }

    function onPointerUp(event) {
        document.removeEventListener("pointermove", onPointerMove);
        document.removeEventListener("pointercancel", onPointerCancel);
        if (!dragState) return;

        const state = dragState;
        if (!state.moved) {
    
            if (state.type === "tool") {
                submitInspection(state.toolId);
            } else {
                setFeedback("Теперь перетащите инструмент на предмет или нажмите на нужный инструмент.");
            }
            cleanDrag();
            return;
        }

        suppressNextClick = true;
        const targets = getDropTargets(event.clientX, event.clientY);

        if (state.type === "artifact" && targets.tool) {
            submitInspection(targets.tool.dataset.toolId);
        } else if (state.type === "tool" && targets.artifact) {
            submitInspection(state.toolId);
        } else if (state.type === "artifact" && targets.mat) {
            setArtifactOnMat();
        } else if (state.type === "artifact" && targets.surface) {
            setArtifactOnDesk(event.clientX, event.clientY);
        } else if (state.type === "artifact") {
            setFeedback("Положите предмет на стол, подложку или один из инструментов.");
        }

        cleanDrag();
        window.setTimeout(() => { suppressNextClick = false; }, 250);
    }

    function onPointerCancel() {
        document.removeEventListener("pointermove", onPointerMove);
        document.removeEventListener("pointerup", onPointerUp);
        cleanDrag();
    }


    document.addEventListener("pointerdown", onPointerDown);

    tools.forEach(tool => {
        tool.addEventListener("keydown", event => {
            if (event.key === "Enter" || event.key === " ") {
                event.preventDefault();
                submitInspection(tool.dataset.toolId);
            }
        });
    });


    document.addEventListener("click", event => {
        if (!suppressNextClick) return;
        if (event.target.closest(".tool-card, #artifactObject")) {
            event.preventDefault();
            event.stopPropagation();
        }
    }, true);
})();
