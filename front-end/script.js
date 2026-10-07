// script.js
document.addEventListener('DOMContentLoaded', () => {
    const customSelects = document.querySelectorAll('.custom-select');

    customSelects.forEach(select => {
        const valueDisplay = select.querySelector('.select-value');
        const hiddenInput = select.querySelector('input[type="hidden"]');
        const options = select.querySelectorAll('.option:not(.disabled)');

        select.addEventListener('click', (e) => {
            if (select.classList.contains('somente-leitura')) {
                return;
            }

            customSelects.forEach(otherSelect => {
                if (otherSelect !== select) {
                    otherSelect.classList.remove('active');
                }
            });
            
            select.classList.toggle('active');
        });

        select.addEventListener('keydown', (e) => {
            if (select.classList.contains('somente-leitura')) {
                return;
            }

            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                select.click();
            }
        });

        options.forEach(option => {
            option.addEventListener('click', (e) => {
                e.stopPropagation();

                if (select.classList.contains('somente-leitura')) {
                    return;
                }
                
                const selectedText = e.target.textContent.replace(/\s+/g, ' ').trim();
                const selectedValue = e.target.getAttribute('data-value') || '';

                valueDisplay.textContent = selectedText;
                
                hiddenInput.value = selectedValue;
                hiddenInput.dispatchEvent(new Event('change', { bubbles: true }));

                select.querySelectorAll('.option').forEach(opt => opt.classList.remove('selected'));
                e.target.classList.add('selected');

                select.classList.remove('active');
            });
        });
    });

    document.addEventListener('click', (e) => {
        if (!e.target.closest('.custom-select')) {
            customSelects.forEach(select => {
                select.classList.remove('active');
            });
        }
    });
});