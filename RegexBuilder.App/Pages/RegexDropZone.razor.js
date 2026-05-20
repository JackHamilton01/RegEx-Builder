export function pageLoaded(dotNetHelper) {
    const $jq = window.jQuery;

    $jq(".regex-item").draggable({
        helper: "clone",          
        appendTo: "body",          
        connectToSortable: "#drop-zone",
        revert: "invalid",
        zIndex: 9999,              
        scroll: false,
        start: function (event, ui) {
            // Force the body to hide any potential overflow the moment drag starts
            $jq('body').css('overflow-x', 'hidden');
        },
        stop: function (event, ui) {
            // Clean up
            $jq('body').css('overflow-x', 'hidden');
        }
    });

    $jq("#drop-zone").sortable({
        items: ".regex-badge",
        tolerance: "pointer",
        placeholder: "sortable-placeholder", // Use a custom class
        forcePlaceholderSize: true,
        start: function (e, ui) {
            // Force the placeholder to be visible
            ui.placeholder.css('visibility', 'visible');
        },
        receive: function (event, ui) {
            const tokenValue = $jq(ui.helper).attr("data-token");
            $jq(ui.helper).remove();
            dotNetHelper.invokeMethodAsync('AddToken', tokenValue);
        },
        stop: function (event, ui) {
            const newOrder = [];
            $jq("#drop-zone .regex-badge").each(function () {
                newOrder.push($jq(this).attr("data-token"));
            });
            dotNetHelper.invokeMethodAsync('UpdateFullOrder', newOrder);
        }
    });
}

window.copyToClipboard = (text) => {
    navigator.clipboard.writeText(text).then(() => {
        // Optional: Trigger a visual "Copied!" feedback here
        // alert("Copied to clipboard!");
    });
};