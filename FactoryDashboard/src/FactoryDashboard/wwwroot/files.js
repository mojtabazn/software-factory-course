// A browser gives pasted files to nobody. Hand them to the file input, so Blazor sees them like chosen files.
document.addEventListener('paste', event => {
    const input = document.querySelector('input[type=file][data-paste]:enabled');
    if (!input || event.clipboardData.files.length === 0) return;
    event.preventDefault();
    input.files = event.clipboardData.files;
    input.dispatchEvent(new Event('change', { bubbles: true }));
});
