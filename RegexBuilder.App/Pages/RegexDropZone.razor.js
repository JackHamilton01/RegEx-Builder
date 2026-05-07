export function pageLoaded(dotNetHelper) {
    const $jq = window.jQuery;

    console.log("Initializing Draggables via Blazor Lifecycle...");

    $jq(".regex-item").draggable({
        helper: "clone",
        revert: "invalid",
        zIndex: 1000,
        appendTo: "body"
    });

    $jq("#drop-zone").droppable({
        accept: ".regex-item",
        tolerance: "pointer", 
        hoverClass: "bg-warning-subtle",
        drop: function (event, ui) {
            const tokenValue = $jq(ui.draggable).data("token");
            dotNetHelper.invokeMethodAsync('AddToken', tokenValue);
        }
    });
}