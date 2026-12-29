
window.dropdownPortal = {
    /**
     * Positions the dropdown directly adjacent to the trigger and listens for outside clicks.
     * @param {HTMLElement} triggerEl - Trigger button/box
     * @param {HTMLElement} dropdownEl - Dropdown menu element
     * @param {object} dotNetHelper - DotNetObjectReference for invoking CloseFromOutside
     */
    position: function (triggerEl, dropdownEl, dotNetHelper) {
        if (!triggerEl || !dropdownEl) return;

        function updatePosition() {
            if (!triggerEl || !dropdownEl) return;
            const rect = triggerEl.getBoundingClientRect();

            // If trigger element has scrolled entirely off the screen, hide the dropdown
            if (rect.bottom < 0 || rect.top > window.innerHeight) {
                dropdownEl.style.display = 'none';
                return;
            } else {
                dropdownEl.style.display = 'block';
            }

            const spaceBelow = window.innerHeight - rect.bottom;
            const spaceAbove = rect.top;
            const dropdownHeight = dropdownEl.offsetHeight || 260;
            const openUpward = spaceBelow < 220 && spaceAbove > spaceBelow;

            // Ensure dropdown is at least as wide as trigger, but with a readable minimum width
            const minWidth = Math.max(rect.width, 220);
            let left = rect.left;

            // Prevent dropdown from overflowing the right side of the screen
            if (left + minWidth > window.innerWidth - 8) {
                left = Math.max(8, window.innerWidth - minWidth - 8);
            }

            dropdownEl.style.position = 'fixed';
            dropdownEl.style.left = left + 'px';
            dropdownEl.style.width = minWidth + 'px';
            dropdownEl.style.zIndex = '100000';

            if (openUpward) {
                dropdownEl.style.bottom = (window.innerHeight - rect.top + 4) + 'px';
                dropdownEl.style.top = 'auto';
            } else {
                dropdownEl.style.top = (rect.bottom + 4) + 'px';
                dropdownEl.style.bottom = 'auto';
            }
        }

        // Run position update immediately
        updatePosition();

        // Click-outside listener without requiring any transparent DOM backdrop overlay
        function handleOutsidePointer(e) {
            if (!triggerEl || !dropdownEl) return;
            if (triggerEl.contains(e.target) || dropdownEl.contains(e.target)) {
                return;
            }
            if (dotNetHelper) {
                try {
                    dotNetHelper.invokeMethodAsync('CloseFromOutside');
                } catch (err) { }
            }
        }

        // Clean up existing handlers on this trigger if present
        this.cleanup(triggerEl);

        // Save handlers and attach listeners for real-time tracking
        triggerEl._dropdownScrollHandler = updatePosition;
        triggerEl._dropdownOutsideHandler = handleOutsidePointer;

        window.addEventListener('scroll', updatePosition, { capture: true, passive: true });
        window.addEventListener('resize', updatePosition, { passive: true });
        // Use capture phase so outside clicks are caught reliably across shadow DOM / tables
        document.addEventListener('pointerdown', handleOutsidePointer, true);
    },

    /**
     * Cleans up scroll, resize, and outside click listeners when dropdown closes.
     * @param {HTMLElement} triggerEl - Trigger element reference
     */
    cleanup: function (triggerEl) {
        if (!triggerEl) return;
        if (triggerEl._dropdownScrollHandler) {
            window.removeEventListener('scroll', triggerEl._dropdownScrollHandler, true);
            window.removeEventListener('resize', triggerEl._dropdownScrollHandler, true);
            delete triggerEl._dropdownScrollHandler;
        }
        if (triggerEl._dropdownOutsideHandler) {
            document.removeEventListener('pointerdown', triggerEl._dropdownOutsideHandler, true);
            delete triggerEl._dropdownOutsideHandler;
        }
    }
};
