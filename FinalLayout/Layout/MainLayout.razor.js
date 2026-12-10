class DrawerScrollMonitor {
    #wrapper;
    #scrollable;
    #resizeObserver;
    #mutationObserver;
    #abortController;

    constructor(wrapper, scrollable) {
        this.#wrapper = wrapper;
        this.#scrollable = scrollable;
        this.#abortController = new AbortController();
    }

    start() {
        const update = () => this.update();

        this.#scrollable.addEventListener('scroll', update, {
            passive: true,
            signal: this.#abortController.signal,
        });

        this.#resizeObserver = new ResizeObserver(update);
        this.#resizeObserver.observe(this.#scrollable);

        this.#mutationObserver = new MutationObserver(update);
        this.#mutationObserver.observe(this.#scrollable, {
            childList: true,
            subtree: true,
        });

        update();
    }

    update() {
        const { scrollTop, clientHeight, scrollHeight } = this.#scrollable;
        const canScrollDown = scrollHeight - clientHeight - scrollTop > 1;
        this.#wrapper.dataset.canScrollDown = canScrollDown ? 'true' : 'false';
    }

    scrollDown() {
        const step = Math.max(this.#scrollable.clientHeight * 0.6, 112);
        this.#scrollable.scrollBy({ top: step, behavior: 'smooth' });
    }

    dispose() {
        this.#abortController.abort();
        this.#resizeObserver?.disconnect();
        this.#mutationObserver?.disconnect();
        delete this.#wrapper.dataset.canScrollDown;
    }
}

let monitor;

export function initialize(wrapper, scrollable) {
    monitor?.dispose();
    if (!(wrapper instanceof Element) || !(scrollable instanceof Element)) {
        return;
    }

    monitor = new DrawerScrollMonitor(wrapper, scrollable);
    monitor.start();
}

export function scrollDown() {
    monitor?.scrollDown();
}

export function dispose() {
    monitor?.dispose();
    monitor = undefined;
}
