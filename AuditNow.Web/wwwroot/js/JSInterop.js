// noinspection JSUnusedGlobalSymbols

// --- Authorization Cookie

async function postAuthorization(requestPath, jsonAuthorization, expiry) {
    const formData = new FormData();
    formData.append('value', jsonAuthorization);
    formData.append('expiry', expiry);
    const response = await fetch(requestPath, {
        method: 'POST',
        body: formData,
        credentials: 'same-origin',
    });

    if (!response.ok) {
        console.log('postAuthorization() Response Not Ok');
        throw new Error(`HTTP Error! Status: ${response.status}`);
    }
}

async function deleteAuthorization(requestPath) {
    const response = await fetch(requestPath, {
        method: 'DELETE',
        credentials: 'same-origin',
    });

    if (!response.ok) {
        console.log('deleteAuthorization() Response Not Ok');
        throw new Error(`HTTP Error! Status: ${response.status}`);
    }
}

// --- Interop Callback

function registerEventCallback(eventElement, eventName, callBackHost, callBackName, callBackReference) {
    eventElement.addEventListener(eventName, async _ => {
        await callBackHost.invokeMethodAsync(callBackName, callBackReference);
    });
}

// --- Document and Window

function setTitle(title) {
    document.title = title;
}

function jsAlert(message) {
    return alert(message);
}

function jsPrompt(message) {
    return prompt(message);
}

function jsPromptWithDefaultValue(message, defaultValue) {
    return prompt(message, defaultValue);
}

function setElementPropertyById(elementId, propertyName, value) {
    setElementProperty(document.getElementById(elementId), propertyName, value);
}

function setElementProperty(element, propertyName, value) {
    element[propertyName] = value;
}

function clickElementById(elementId) {
    clickElement(document.getElementById(elementId));
}

function clickElement(element) {
    element.click();
}

function focusElementById(elementId, ms) {
    focusElement(document.getElementById(elementId), ms);
}

function focusElement(element, ms) {
    setTimeout(function () {
        element.focus();
    }, ms);
}

function scrollToElementById(elementId, ms) {
    scrollToElement(document.getElementById(elementId), ms);
}

function scrollToElement(element, ms) {
    setTimeout(function () {
        element.scrollIntoView();
    }, 250);
}

// --- Printing

function printElementById(rootElementId) {
    printElement(document.getElementById(rootElementId));
}

function printElement(rootElement) {
    const tBody = $(document.body);
    const tRootElement = $(rootElement);

    tBody.addClass('no-print');
    tRootElement.addClass('print-root');
    window.print();
    tRootElement.removeClass('print-root');
    tBody.removeClass('no-print');
}

// --- Download

function downloadFromUrl(url, fileName) {
    const anchorElement = document.createElement('a');
    anchorElement.href = url;
    anchorElement.download = fileName ?? 'file.dat';
    anchorElement.click();
    anchorElement.remove();
}

function downloadFromByteArray(byteArray, fileName, contentType) {
    const blob = new Blob([byteArray], {type: contentType});
    const url = URL.createObjectURL(blob);
    downloadFromUrl(url, fileName);
    URL.revokeObjectURL(url);
}

function downloadFromBase64Array(base64Array, fileName, contentType) {
    const numArray = atob(base64Array).split('').map(c => c.charCodeAt(0));
    const uint8Array = new Uint8Array(numArray);
    const blob = new Blob([uint8Array], {type: contentType});
    const url = URL.createObjectURL(blob);
    downloadFromUrl(url, fileName);
    URL.revokeObjectURL(url);
}

// --- Storage

function getLocalStorage(key) {
    return window.localStorage.getItem(key);
}

function setLocalStorage(key, value) {
    window.localStorage.setItem(key, value);
}

function removeLocalStorage(key) {
    window.localStorage.removeItem(key);
}

function clearLocalStorage() {
    return window.localStorage.clear();
}

function getSessionStorage(key) {
    return window.sessionStorage.getItem(key);
}

function setSessionStorage(key, value) {
    window.sessionStorage.setItem(key, value);
}

function removeSessionStorage(key) {
    window.sessionStorage.removeItem(key);
}

function clearSessionStorage() {
    return window.sessionStorage.clear();
}

// --- Modal

function showModal(modalElement) {
    const tModal = bootstrap.Modal.getOrCreateInstance(modalElement);
    tModal.show();
}

function hideModal(modalElement) {
    const tModal = bootstrap.Modal.getOrCreateInstance(modalElement);
    tModal.hide();
}

// --- Tab

function showTabById(tabElementId) {
    showTab(document.getElementById(tabElementId));
}

function showTab(tabElement) {
    const tTab = bootstrap.Tab.getOrCreateInstance(tabElement);
    tTab.show();
}

// --- Collapse

function showCollapseById(collapseElementId) {
    showCollapse(document.getElementById(collapseElementId));
}

function showCollapse(collapseElement) {
    const tCollapse = bootstrap.Collapse.getOrCreateInstance(collapseElement);
    tCollapse.show();
}

function hideCollapseById(collapseElementId) {
    hideCollapse(document.getElementById(collapseElementId));
}

function hideCollapse(collapseElement) {
    const tCollapse = bootstrap.Collapse.getOrCreateInstance(collapseElement);
    tCollapse.hide();
}

function toggleCollapseById(collapseElementId) {
    toggleCollapse(document.getElementById(collapseElementId));
}

function toggleCollapse(collapseElement) {
    const tCollapse = bootstrap.Collapse.getOrCreateInstance(collapseElement);
    tCollapse.toggle();
}

// --- Tooltip

function initializeTooltipById(tooltipElementId) {
    initializeTooltip(document.getElementById(tooltipElementId));
}

function initializeTooltip(tooltipElement) {
    $(tooltipElement).addClass('tooltip-initialized');
    bootstrap.Tooltip.getOrCreateInstance(tooltipElement);
}

function initializePendingTooltips() {
    $('[data-bs-toggle="tooltip"]')
        .not('.tooltip-initialized')
        .addClass('tooltip-initialized')
        .tooltip();
}

function disposeTooltips() {
    $('[data-bs-toggle="tooltip"].tooltip-initialized')
        .removeClass('tooltip-initialized')
        .tooltip('dispose');
}

// --- Popover

function initializePendingPopovers() {
    $('.popTip[data-bs-toggle="popover"]')
        .each(function (i, e) {
            bootstrap.Popover.getOrCreateInstance(e, {
                html: true,
                content: function () {
                    return $('.d-none', $(e).parent()).html();
                },
            });
        });
}

function initializePopoverById(popoverElementId) {
    initializePopover(document.getElementById(popoverElementId));
}

function initializePopover(popoverElement) {
    bootstrap.Popover.getOrCreateInstance(popoverElement, {
        html: true,
        content: function () {
            return $('.d-none', $(popoverElement).parent()).html();
        },
    });
}

function showPopoverById(popoverElementId) {
    showPopover(document.getElementById(popoverElementId));
}

function showPopover(popoverElement) {
    $(popoverElement).addClass('popover-initialized');
    const tPopover = bootstrap.Popover.getOrCreateInstance(popoverElement);
    tPopover.show();
}

function hidePopoverById(popoverElementId) {
    hidePopover(document.getElementById(popoverElementId));
}

function hidePopover(popoverElement) {
    $(popoverElement).addClass('popover-initialized');
    const tPopover = bootstrap.Popover.getOrCreateInstance(popoverElement);
    tPopover.hide();
}

function togglePopoverById(popoverElementId) {
    togglePopover(document.getElementById(popoverElementId));
}

function togglePopover(popoverElement) {
    $(popoverElement).addClass('popover-initialized');
    const tPopover = bootstrap.Popover.getOrCreateInstance(popoverElement);
    tPopover.toggle();
}

function disposePopovers() {
    $('.popTip[data-bs-toggle="popover"]')
        .each(function (i, e) {
            bootstrap.Popover.getInstance(e)?.dispose();
        });
}

// --- Masonry

function makeMasonry() {
    $('.masonry-grid')
        .not('.masonry-initialized')
        .addClass('masonry-initialized')
        .masonry({"percentPosition": true});
    $('.masonry-grid.masonry-initialized').masonry('reloadItems');
}
