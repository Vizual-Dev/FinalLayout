window.themeManager = {
    setTheme: function (url) {
        const current = document.getElementById("telerik-theme");

        if (!current) {
            return Promise.reject(
                new Error("Unable to locate the theme stylesheet.")
            );
        }

        if (current.href === new URL(url, document.baseURI).href) {
            return Promise.resolve();
        }

        return new Promise((resolve, reject) => {
            const next = document.createElement("link");

            next.rel = "stylesheet";
            next.href = url;

            const fail = () => {
                clearTimeout(timeout);
                next.onload = null;
                next.onerror = null;
                next.remove();

                reject(new Error(`Unable to load theme: ${url}`));
            };

            const timeout = setTimeout(fail, 15000);

            next.onload = () => {
                clearTimeout(timeout);

                current.remove();
                next.id = "telerik-theme";

                resolve();
            };

            next.onerror = fail;

            current.after(next);
        });
    }
};