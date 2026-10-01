// script.js
document.addEventListener('DOMContentLoaded', () => {
    const customSelects = document.querySelectorAll('.custom-select');

    customSelects.forEach(select => {
        const valueDisplay = select.querySelector('.select-value');
        const hiddenInput = select.querySelector('input[type="hidden"]');
        const options = select.querySelectorAll('.option:not(.disabled)');

        select.addEventListener('click', (e) => {
            customSelects.forEach(otherSelect => {
                if (otherSelect !== select) {
                    otherSelect.classList.remove('active');
                }
            });
            
            select.classList.toggle('active');
        });

        select.addEventListener('keydown', (e) => {
            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                select.click();
            }
        });

        options.forEach(option => {
            option.addEventListener('click', (e) => {
                e.stopPropagation(); 
                
                const selectedText = e.target.textContent;
                const selectedValue = e.target.getAttribute('data-value');

                valueDisplay.textContent = selectedText;
                
                hiddenInput.value = selectedValue;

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