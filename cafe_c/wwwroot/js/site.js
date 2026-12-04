(function () {
    "use strict";

    function initFightMenu() {
        const btn = document.getElementById("fightMenuBtn");
        const menu = document.getElementById("fightMenu");
        if (!btn || !menu) return;

        const closeTargets = menu.querySelectorAll("[data-menu-close]");
        const links = menu.querySelectorAll("a");

        function open() {
            menu.classList.add("is-open");
            menu.setAttribute("aria-hidden", "false");
            btn.setAttribute("aria-expanded", "true");
            document.body.style.overflow = "hidden";
        }
        function close() {
            menu.classList.remove("is-open");
            menu.setAttribute("aria-hidden", "true");
            btn.setAttribute("aria-expanded", "false");
            document.body.style.overflow = "";
        }

        btn.addEventListener("click", function () {
            menu.classList.contains("is-open") ? close() : open();
        });
        closeTargets.forEach(function (el) { el.addEventListener("click", close); });
        links.forEach(function (link) { link.addEventListener("click", function () { window.setTimeout(close, 140); }); });
        document.addEventListener("keydown", function (e) { if (e.key === "Escape" && menu.classList.contains("is-open")) close(); });
    }

    function initReveal() {
        const selector = [
            ".stat-card", ".panel", ".equipment-card", ".detail-hero",
            ".form-page .panel", ".filter-bar", ".empty-state", ".section-portal-card"
        ].join(",");
        const nodes = document.querySelectorAll(selector);
        if (!nodes.length) return;

        const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        nodes.forEach(function (el, idx) {
            if (el.classList.contains("hero")) return;
            el.classList.add("reveal");
            el.style.animationDelay = ((idx % 4) * 65) + "ms";
            if (reduceMotion) el.classList.add("is-visible");
        });
        if (reduceMotion) return;

        const io = new IntersectionObserver(function (entries) {
            entries.forEach(function (entry) {
                if (entry.isIntersecting) {
                    entry.target.classList.add("is-visible");
                    io.unobserve(entry.target);
                }
            });
        }, { threshold: 0.08, rootMargin: "0px 0px -4% 0px" });

        nodes.forEach(function (el) { if (!el.classList.contains("is-visible")) io.observe(el); });
    }

    function initImagePreview() {
        const input = document.querySelector("[data-image-input]");
        const preview = document.querySelector("[data-image-preview]");
        const fallback = "https://images.unsplash.com/photo-1495474472287-4d71bcdd2085?auto=format&fit=crop&w=900&q=80";

        document.querySelectorAll("img[data-img-fallback]").forEach(function (image) {
            image.addEventListener("error", function () {
                if (image.dataset.fallbackApplied) return;
                image.dataset.fallbackApplied = "true";
                image.src = fallback;
            });
        });

        if (!input || !preview) return;
        const img = preview.querySelector("img");
        const empty = preview.querySelector(".image-preview__empty, .preview-empty");

        function render(url) {
            const value = (url || "").trim();
            if (!value) {
                if (img) { img.removeAttribute("src"); img.style.display = "none"; }
                if (empty) empty.style.display = "grid";
                return;
            }
            if (!img) return;
            img.onload = function () { img.style.display = "block"; if (empty) empty.style.display = "none"; };
            img.onerror = function () {
                img.removeAttribute("src"); img.style.display = "none";
                if (empty) { empty.style.display = "grid"; empty.innerHTML = '<div><i class="fa-solid fa-image-slash"></i> No se pudo cargar la imagen</div>'; }
            };
            img.src = value;
        }

        render(input.value);
        input.addEventListener("input", function () { render(input.value); });
        input.addEventListener("change", function () { render(input.value); });

        document.querySelectorAll("[data-preset-image]").forEach(function (chip) {
            chip.addEventListener("click", function () {
                input.value = chip.getAttribute("data-preset-image");
                if (empty) empty.innerHTML = '<div><i class="fa-regular fa-image"></i> Vista previa</div>';
                render(input.value);
                input.dispatchEvent(new Event("change", { bubbles: true }));
                input.focus();
            });
        });
    }

    function initConfirmations() {
        document.querySelectorAll("[data-confirm]").forEach(function (el) {
            el.addEventListener("click", function (e) {
                if (!window.confirm(el.getAttribute("data-confirm"))) e.preventDefault();
            });
        });
    }

    function initAlerts() {
        document.querySelectorAll(".alert-auto, .alert-rocky--success").forEach(function (alert) {
            window.setTimeout(function () {
                if (window.bootstrap && window.bootstrap.Alert) {
                    window.bootstrap.Alert.getOrCreateInstance(alert).close();
                } else { alert.remove(); }
            }, 6500);
        });
    }

    function initCounters() {
        const counters = document.querySelectorAll("[data-count]");
        if (!counters.length) return;
        const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        counters.forEach(function (el) {
            const target = parseInt(el.getAttribute("data-count"), 10) || 0;
            if (reduceMotion) { el.textContent = target; return; }
            const start = performance.now(); const duration = 950;
            function frame(now) {
                const p = Math.min((now - start) / duration, 1);
                el.textContent = Math.round(target * (1 - Math.pow(1 - p, 3)));
                if (p < 1) requestAnimationFrame(frame);
            }
            requestAnimationFrame(frame);
        });
    }

    function initPagoTarjeta() {
        const contenedor = document.getElementById("datosTarjeta");
        const efectivo = document.getElementById("pagoEfectivo");
        const tarjeta = document.getElementById("pagoTarjeta");
        const generar = document.getElementById("generarEjemplo");
        if (!contenedor || !efectivo || !tarjeta) return;

        function actualizar() {
            contenedor.hidden = !tarjeta.checked;
        }

        efectivo.addEventListener("change", actualizar);
        tarjeta.addEventListener("change", actualizar);
        actualizar();

        if (generar) {
            generar.addEventListener("click", function () {
                const numero = document.getElementById("tarjetaNumero");
                const titular = document.getElementById("tarjetaTitular");
                const vence = document.getElementById("tarjetaVencimiento");
                const cvv = document.getElementById("tarjetaCvv");
                if (numero) numero.value = "4242 4242 4242 4242";
                if (titular) titular.value = "Cliente de Prueba";
                if (vence) vence.value = "12/30";
                if (cvv) cvv.value = "123";
                tarjeta.checked = true;
                actualizar();
            });
        }
    }

    function initPersonalizarModals() {
        let pendingSelector = null;

        function openFallbackModal(modalEl) {
            if (!modalEl) return;
            if (window.bootstrap && window.bootstrap.Modal) {
                window.bootstrap.Modal.getOrCreateInstance(modalEl).show();
                return;
            }
            document.querySelectorAll(".modal-backdrop.js-fallback-backdrop").forEach(function (b) { b.remove(); });
            const backdrop = document.createElement("div");
            backdrop.className = "modal-backdrop fade show js-fallback-backdrop";
            document.body.appendChild(backdrop);

            modalEl.style.display = "block";
            modalEl.removeAttribute("aria-hidden");
            modalEl.setAttribute("aria-modal", "true");
            modalEl.classList.add("show");
            document.body.classList.add("modal-open");
            document.body.style.overflow = "hidden";

            function closeFallback() {
                modalEl.classList.remove("show");
                modalEl.style.display = "none";
                modalEl.setAttribute("aria-hidden", "true");
                modalEl.removeAttribute("aria-modal");
                backdrop.remove();
                document.body.classList.remove("modal-open");
                document.body.style.overflow = "";
            }

            backdrop.addEventListener("click", closeFallback);
            modalEl.onclick = function (ev) {
                if (ev.target === modalEl || ev.target.closest('[data-bs-dismiss="modal"]')) {
                    closeFallback();
                }
            };
        }

        if (!(window.bootstrap && window.bootstrap.Modal)) {
            const script = document.createElement("script");
            script.src = "/lib/bootstrap/dist/js/bootstrap.bundle.min.js?v=fixed";
            script.onload = function () {
                if (pendingSelector && window.bootstrap && window.bootstrap.Modal) {
                    const el = document.querySelector(pendingSelector);
                    pendingSelector = null;
                    if (el) window.bootstrap.Modal.getOrCreateInstance(el).show();
                }
            };
            document.head.appendChild(script);
        }

        document.addEventListener("click", function (e) {
            const trigger = e.target.closest('[data-bs-toggle="modal"]');
            if (!trigger) return;
            if (window.bootstrap && window.bootstrap.Modal) return;

            e.preventDefault();
            const sel = trigger.getAttribute("data-bs-target") || trigger.getAttribute("href");
            if (!sel) return;
            const modalEl = document.querySelector(sel);
            if (!modalEl) return;
            pendingSelector = null;
            openFallbackModal(modalEl);
        });
    }

    document.addEventListener("DOMContentLoaded", function () {
        initPersonalizarModals();
        initFightMenu();
        initReveal();
        initImagePreview();
        initConfirmations();
        initAlerts();
        initCounters();
        initPagoTarjeta();
    });
})();
