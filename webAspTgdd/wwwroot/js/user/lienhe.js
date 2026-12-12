function addNewFileInput(input) {
    if (input.files.length > 0) {
        const container = document.getElementById('file-container');
        if (container.lastElementChild === input) {
            const newInput = document.createElement('input');
            newInput.type = 'file';
            newInput.name = 'fileDinhKem';
            newInput.className = 'form-control mb-2';
            newInput.accept = 'image/*, video/*';
            newInput.onchange = function() { addNewFileInput(this); };
            container.appendChild(newInput);
        }
    }
}