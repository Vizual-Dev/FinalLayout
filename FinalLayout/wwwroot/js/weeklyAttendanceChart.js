const refreshMethod = "RefreshChartAsync";
const resizeDebounceDelay = 100;

export function observe(container, dotNetRef) {
    let lastWidth = container.getBoundingClientRect().width;
    let timeoutId;
    let disposed = false;

    const observer = new ResizeObserver(entries => {
        const width = entries[0].contentRect.width;
        if (width === lastWidth) {
            return;
        }

        lastWidth = width;
        clearTimeout(timeoutId);
        if (width <= 0) {
            return;
        }

        timeoutId = setTimeout(async () => {
            try {
                await dotNetRef.invokeMethodAsync(refreshMethod);
            } catch (error) {
                if (!disposed) {
                    console.error("Unable to refresh the weekly attendance chart.", error);
                }
            }
        }, resizeDebounceDelay);
    });

    observer.observe(container);

    return {
        dispose() {
            disposed = true;
            clearTimeout(timeoutId);
            observer.disconnect();
        }
    };
}
