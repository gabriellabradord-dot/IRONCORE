/* ==========================================================================
   IRONCORE · interacciones UI
   ========================================================================== */
(function () {
    "use strict";

    /* ---------- Menú hamburguesa glass ---------- */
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
        links.forEach(function (link) { link.addEventListener("click", function () { window.setTimeout(close, 120); }); });
        document.addEventListener("keydown", function (e) { if (e.key === "Escape" && menu.classList.contains("is-open")) close(); });
    }

    /* ---------- Scroll reveal / punch-in ---------- */
    function initReveal() {
        const selector = [
            ".stat-card", ".panel", ".equipment-card", ".detail-hero",
            ".form-page .panel", ".filter-bar", ".empty-state"
        ].join(",");
        const nodes = document.querySelectorAll(selector);
        if (!nodes.length) return;

        const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        nodes.forEach(function (el, idx) {
            if (el.classList.contains("hero")) return;
            el.classList.add("reveal");
            el.style.animationDelay = ((idx % 4) * 90) + "ms";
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
        }, { threshold: 0.12, rootMargin: "0px 0px -8% 0px" });

        nodes.forEach(function (el) { if (!el.classList.contains("is-visible")) io.observe(el); });
    }

    /* ---------- Preview de imágenes de equipos ---------- */
    function initImagePreview() {
        const input = document.querySelector("[data-image-input]");
        const preview = document.querySelector("[data-image-preview]");
        const fallback = "https://images.unsplash.com/photo-1534438327276-14e5300c3a48?auto=format&fit=crop&w=900&q=80";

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

    /* ---------- Validación de fecha duplicada (mantenimientos) ---------- */
    function initMaintenanceForm() {
        const form = document.querySelector("[data-maintenance-form]");
        if (!form) return;

        const equipo = form.querySelector('[name="Mantenimiento.EquipoId"]');
        const fecha = form.querySelector('[name="Mantenimiento.Fecha"]');
        const id = form.querySelector('[name="Mantenimiento.Id"]');
        const feedback = form.querySelector("[data-date-feedback]");
        const submit = form.querySelector('[data-submit-maintenance]');
        if (!equipo || !fecha || !feedback) return;

        let controller = null;
        let duplicated = false;

        function setState(type, message) {
            feedback.hidden = false;
            feedback.className = "alert mt-3 mb-0 alert-" + type;
            feedback.innerHTML =
                '<i class="fa-solid ' +
                (type === "success" ? "fa-circle-check" : type === "danger" ? "fa-circle-xmark" : "fa-circle-info") +
                '"></i><span>' + message + "</span>";
            duplicated = type === "danger";
            if (submit) submit.disabled = duplicated;
            fecha.classList.toggle("input-validation-error", duplicated);
        }
        function clearState() {
            feedback.hidden = true; feedback.innerHTML = "";
            duplicated = false;
            if (submit) submit.disabled = false;
            fecha.classList.remove("input-validation-error");
        }
        async function validateDate() {
            if (!equipo.value || !fecha.value) { clearState(); return; }
            if (controller) controller.abort();
            controller = new AbortController();
            const params = new URLSearchParams({ equipoId: equipo.value, fecha: fecha.value });
            if (id && id.value) params.set("id", id.value);
            setState("info", "Verificando disponibilidad de la fecha…");
            try {
                const response = await fetch("/api/mantenimientos/validar-fecha?" + params.toString(), {
                    signal: controller.signal, headers: { Accept: "application/json" }
                });
                if (!response.ok) { clearState(); return; }
                const data = await response.json();
                data.disponible ? setState("success", "Fecha disponible para este equipo.")
                                : setState("danger", data.mensaje || "Ese equipo ya tiene un mantenimiento en esta fecha.");
            } catch (error) { if (error.name !== "AbortError") clearState(); }
        }

        equipo.addEventListener("change", validateDate);
        fecha.addEventListener("change", validateDate);
        form.addEventListener("submit", function (event) { if (duplicated) { event.preventDefault(); fecha.focus(); } });
        if (form.dataset.checkOnLoad === "true") validateDate();
    }

    /* ---------- Confirmación acciones destructivas ---------- */
    function initConfirmations() {
        document.querySelectorAll("[data-confirm]").forEach(function (el) {
            el.addEventListener("click", function (e) {
                if (!window.confirm(el.getAttribute("data-confirm"))) e.preventDefault();
            });
        });
    }

    /* ---------- Auto-cierre alertas ---------- */
    function initAlerts() {
        document.querySelectorAll(".alert-auto, .alert-rocky--success").forEach(function (alert) {
            window.setTimeout(function () {
                if (window.bootstrap && window.bootstrap.Alert) {
                    window.bootstrap.Alert.getOrCreateInstance(alert).close();
                } else { alert.remove(); }
            }, 6500);
        });
    }

    /* ---------- Contadores dashboard ---------- */
    function initCounters() {
        const counters = document.querySelectorAll("[data-count]");
        if (!counters.length) return;
        const reduceMotion = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
        counters.forEach(function (el) {
            const target = parseInt(el.getAttribute("data-count"), 10) || 0;
            if (reduceMotion) { el.textContent = target; return; }
            const start = performance.now(); const duration = 900;
            function frame(now) {
                const p = Math.min((now - start) / duration, 1);
                el.textContent = Math.round(target * (1 - Math.pow(1 - p, 3)));
                if (p < 1) requestAnimationFrame(frame);
            }
            requestAnimationFrame(frame);
        });
    }

    function initCharacterCounter() {
        const textarea = document.querySelector("[data-char-count]");
        const output = document.querySelector("[data-char-output]");
        if (!textarea || !output) return;
        const max = textarea.getAttribute("maxlength") || 500;
        function update() { output.textContent = textarea.value.length + " / " + max; }
        textarea.addEventListener("input", update); update();
    }

    document.addEventListener("DOMContentLoaded", function () {
        initFightMenu();
        initReveal();
        initImagePreview();
        initMaintenanceForm();
        initConfirmations();
        initAlerts();
        initCounters();
        initCharacterCounter();
    });
})();
