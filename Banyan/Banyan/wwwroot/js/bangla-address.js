import { detectEncoding, toUnicode } from '/js/bijoy-unicode.js';

function convertLegacyBanglaElements() {
    document.querySelectorAll('[data-bangla-legacy]').forEach(element => {
        const originalText = element.textContent?.trim();
        if (!originalText) return;

        if (detectEncoding(originalText).kind === 'bijoy') {
            element.textContent = toUnicode(originalText, { keepEnglish: true });
        }

        element.removeAttribute('data-bangla-legacy');
    });
}

if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', convertLegacyBanglaElements);
}
else {
    convertLegacyBanglaElements();
}
