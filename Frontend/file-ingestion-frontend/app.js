// Configuration
const API_BASE_URL = 'https://localhost:7000/api';

// Global state
let currentSchemas = [];
let currentFiles = [];

// Initialize the application
document.addEventListener('DOMContentLoaded', function() {
    loadSchemas();
    loadFiles();
    setupFileUpload();
    showSection('upload');
});

// Navigation functions
function showSection(sectionName) {
    // Hide all sections
    document.querySelectorAll('.section').forEach(section => {
        section.classList.add('d-none');
    });
    
    // Show selected section
    document.getElementById(`${sectionName}-section`).classList.remove('d-none');
    
    // Update navigation
    document.querySelectorAll('.nav-link').forEach(link => {
        link.classList.remove('active');
    });
    event.target.classList.add('active');
}

// Schema Management
async function loadSchemas() {
    try {
        const response = await fetch(`${API_BASE_URL}/schemas`);
        if (!response.ok) throw new Error('Failed to load schemas');
        
        currentSchemas = await response.json();
        renderSchemas();
        updateSchemaSelect();
    } catch (error) {
        console.error('Error loading schemas:', error);
        showToast('Error loading schemas', 'error');
    }
}

function renderSchemas() {
    const container = document.getElementById('schemas-list');
    
    if (currentSchemas.length === 0) {
        container.innerHTML = `
            <div class="text-center text-muted">
                <i class="fas fa-database fa-3x mb-3"></i>
                <p>No schemas found. Create your first schema to get started.</p>
            </div>
        `;
        return;
    }
    
    container.innerHTML = currentSchemas.map(schema => `
        <div class="card mb-3">
            <div class="card-body">
                <div class="d-flex justify-content-between align-items-start">
                    <div>
                        <h6 class="card-title">${escapeHtml(schema.name)}</h6>
                        <p class="card-text text-muted">${escapeHtml(schema.description || 'No description')}</p>
                        <small class="text-muted">
                            Created: ${new Date(schema.createdAt).toLocaleDateString()}
                        </small>
                    </div>
                    <div class="d-flex gap-2">
                        <button class="btn btn-outline-primary btn-sm" onclick="editSchema(${schema.id})">
                            <i class="fas fa-edit"></i>
                        </button>
                        <button class="btn btn-outline-danger btn-sm" onclick="deleteSchema(${schema.id})">
                            <i class="fas fa-trash"></i>
                        </button>
                    </div>
                </div>
                <div class="mt-3">
                    <h6>Fields:</h6>
                    <div class="row">
                        ${schema.fields.map(field => `
                            <div class="col-md-4 mb-2">
                                <span class="badge bg-secondary">
                                    ${escapeHtml(field.name)} (${field.type})
                                    ${field.isRequired ? '<i class="fas fa-asterisk text-danger ms-1"></i>' : ''}
                                </span>
                            </div>
                        `).join('')}
                    </div>
                </div>
            </div>
        </div>
    `).join('');
}

function updateSchemaSelect() {
    const select = document.getElementById('schema-select');
    select.innerHTML = '<option value="">Select a schema...</option>' +
        currentSchemas.map(schema => 
            `<option value="${schema.id}">${escapeHtml(schema.name)}</option>`
        ).join('');
}

// File Upload
function setupFileUpload() {
    const fileInput = document.getElementById('file-input');
    const uploadArea = document.getElementById('file-upload-area');
    
    // File input change
    fileInput.addEventListener('change', handleFileSelect);
    
    // Drag and drop
    uploadArea.addEventListener('dragover', (e) => {
        e.preventDefault();
        uploadArea.classList.add('dragover');
    });
    
    uploadArea.addEventListener('dragleave', () => {
        uploadArea.classList.remove('dragover');
    });
    
    uploadArea.addEventListener('drop', (e) => {
        e.preventDefault();
        uploadArea.classList.remove('dragover');
        const files = e.dataTransfer.files;
        if (files.length > 0) {
            fileInput.files = files;
            handleFileSelect();
        }
    });
    
    // Form submission
    document.getElementById('upload-form').addEventListener('submit', handleFileUpload);
}

function handleFileSelect() {
    const fileInput = document.getElementById('file-input');
    const file = fileInput.files[0];
    
    if (file) {
        const uploadArea = document.getElementById('file-upload-area');
        uploadArea.innerHTML = `
            <i class="fas fa-file fa-3x text-success mb-3"></i>
            <p class="mb-2"><strong>${escapeHtml(file.name)}</strong></p>
            <p class="text-muted mb-2">Size: ${formatFileSize(file.size)}</p>
            <button type="button" class="btn btn-outline-secondary btn-sm" onclick="resetFileInput()">
                Change File
            </button>
        `;
        
        // Show field mapping if schema is selected
        const schemaId = document.getElementById('schema-select').value;
        if (schemaId) {
            showFieldMapping(schemaId);
        }
    }
}

function resetFileInput() {
    document.getElementById('file-input').value = '';
    document.getElementById('file-upload-area').innerHTML = `
        <i class="fas fa-cloud-upload-alt fa-3x text-muted mb-3"></i>
        <p class="mb-2">Drag and drop your file here or click to browse</p>
        <input type="file" class="form-control d-none" id="file-input" accept=".csv,.xlsx,.json">
        <button type="button" class="btn btn-outline-primary" onclick="document.getElementById('file-input').click()">
            Browse Files
        </button>
    `;
    setupFileUpload();
    document.getElementById('field-mapping-section').classList.add('d-none');
}

function showFieldMapping(schemaId) {
    const schema = currentSchemas.find(s => s.id == schemaId);
    if (!schema) return;
    
    const container = document.getElementById('field-mappings');
    container.innerHTML = schema.fields.map(field => `
        <div class="field-mapping">
            <div class="row align-items-center">
                <div class="col-md-5">
                    <label class="form-label">${escapeHtml(field.name)} (${field.type})</label>
                </div>
                <div class="col-md-1 text-center">
                    <i class="fas fa-arrow-right text-muted"></i>
                </div>
                <div class="col-md-6">
                    <select class="form-select" data-schema-field="${field.name}">
                        <option value="">Select file column...</option>
                    </select>
                </div>
            </div>
        </div>
    `).join('');
    
    // Populate file columns (this would be dynamic based on file type)
    populateFileColumns();
    
    document.getElementById('field-mapping-section').classList.remove('d-none');
}

function populateFileColumns() {
    // This is a simplified version - in a real app, you'd parse the file to get actual columns
    const sampleColumns = ['Column1', 'Column2', 'Column3', 'Column4', 'Column5'];
    
    document.querySelectorAll('[data-schema-field]').forEach(select => {
        const currentValue = select.value;
        select.innerHTML = '<option value="">Select file column...</option>' +
            sampleColumns.map(col => `<option value="${col}">${col}</option>`).join('');
        select.value = currentValue;
    });
}

async function handleFileUpload(e) {
    e.preventDefault();
    
    const formData = new FormData();
    const fileInput = document.getElementById('file-input');
    const schemaSelect = document.getElementById('schema-select');
    
    if (!fileInput.files[0]) {
        showToast('Please select a file', 'error');
        return;
    }
    
    if (!schemaSelect.value) {
        showToast('Please select a schema', 'error');
        return;
    }
    
    // Collect field mappings
    const fieldMappings = {};
    document.querySelectorAll('[data-schema-field]').forEach(select => {
        const schemaField = select.getAttribute('data-schema-field');
        const fileColumn = select.value;
        if (fileColumn) {
            fieldMappings[fileColumn] = schemaField;
        }
    });
    
    formData.append('file', fileInput.files[0]);
    formData.append('schemaId', schemaSelect.value);
    formData.append('fieldMappings', JSON.stringify(fieldMappings));
    
    try {
        const response = await fetch(`${API_BASE_URL}/files/upload`, {
            method: 'POST',
            body: formData
        });
        
        if (!response.ok) {
            const error = await response.text();
            throw new Error(error);
        }
        
        const result = await response.json();
        showToast('File uploaded successfully!', 'success');
        resetFileInput();
        loadFiles();
    } catch (error) {
        console.error('Upload error:', error);
        showToast('Upload failed: ' + error.message, 'error');
    }
}

// File Management
async function loadFiles() {
    try {
        const statusFilter = document.getElementById('status-filter').value;
        const url = statusFilter ? 
            `${API_BASE_URL}/files?status=${statusFilter}` : 
            `${API_BASE_URL}/files`;
            
        const response = await fetch(url);
        if (!response.ok) throw new Error('Failed to load files');
        
        currentFiles = await response.json();
        renderFiles();
    } catch (error) {
        console.error('Error loading files:', error);
        showToast('Error loading files', 'error');
    }
}

function renderFiles() {
    const container = document.getElementById('files-list');
    
    if (currentFiles.length === 0) {
        container.innerHTML = `
            <div class="text-center text-muted">
                <i class="fas fa-file fa-3x mb-3"></i>
                <p>No files found.</p>
            </div>
        `;
        return;
    }
    
    container.innerHTML = currentFiles.map(file => `
        <div class="card mb-3">
            <div class="card-body">
                <div class="d-flex justify-content-between align-items-start">
                    <div>
                        <h6 class="card-title">${escapeHtml(file.originalFileName)}</h6>
                        <p class="card-text text-muted">
                            Schema: ${escapeHtml(file.schemaName)} | 
                            Size: ${formatFileSize(file.fileSize)} | 
                            Uploaded: ${new Date(file.uploadedAt).toLocaleString()}
                        </p>
                        ${file.errorMessage ? `
                            <div class="alert alert-danger alert-sm">
                                <i class="fas fa-exclamation-triangle me-2"></i>
                                ${escapeHtml(file.errorMessage)}
                            </div>
                        ` : ''}
                    </div>
                    <div class="d-flex flex-column align-items-end gap-2">
                        <span class="badge status-badge ${getStatusClass(file.status)}">
                            ${file.status}
                        </span>
                        <div class="btn-group btn-group-sm">
                            <button class="btn btn-outline-primary" onclick="downloadFile(${file.id})">
                                <i class="fas fa-download"></i>
                            </button>
                            <button class="btn btn-outline-danger" onclick="deleteFile(${file.id})">
                                <i class="fas fa-trash"></i>
                            </button>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    `).join('');
}

function getStatusClass(status) {
    switch (status) {
        case 'Pending': return 'bg-warning';
        case 'Processing': return 'bg-info';
        case 'Completed': return 'bg-success';
        case 'Failed': return 'bg-danger';
        default: return 'bg-secondary';
    }
}

// Schema Modal Functions
function showCreateSchemaModal() {
    const modal = new bootstrap.Modal(document.getElementById('createSchemaModal'));
    modal.show();
}

function addField() {
    const container = document.getElementById('schema-fields');
    const fieldHtml = `
        <div class="field-mapping">
            <div class="row">
                <div class="col-md-4">
                    <input type="text" class="form-control" placeholder="Field Name" required>
                </div>
                <div class="col-md-3">
                    <select class="form-select" required>
                        <option value="String">String</option>
                        <option value="Number">Number</option>
                        <option value="Date">Date</option>
                    </select>
                </div>
                <div class="col-md-3">
                    <div class="form-check">
                        <input class="form-check-input" type="checkbox">
                        <label class="form-check-label">Required</label>
                    </div>
                </div>
                <div class="col-md-2">
                    <button type="button" class="btn btn-outline-danger btn-sm" onclick="removeField(this)">
                        <i class="fas fa-trash"></i>
                    </button>
                </div>
            </div>
        </div>
    `;
    container.insertAdjacentHTML('beforeend', fieldHtml);
}

function removeField(button) {
    button.closest('.field-mapping').remove();
}

async function createSchema() {
    const name = document.getElementById('schema-name').value;
    const description = document.getElementById('schema-description').value;
    
    if (!name.trim()) {
        showToast('Schema name is required', 'error');
        return;
    }
    
    const fields = [];
    document.querySelectorAll('#schema-fields .field-mapping').forEach(fieldDiv => {
        const inputs = fieldDiv.querySelectorAll('input, select');
        const nameInput = inputs[0];
        const typeSelect = inputs[1];
        const requiredCheckbox = inputs[2];
        
        if (nameInput.value.trim()) {
            fields.push({
                name: nameInput.value.trim(),
                type: typeSelect.value,
                isRequired: requiredCheckbox.checked,
                description: ''
            });
        }
    });
    
    if (fields.length === 0) {
        showToast('At least one field is required', 'error');
        return;
    }
    
    try {
        const response = await fetch(`${API_BASE_URL}/schemas`, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            body: JSON.stringify({
                name: name.trim(),
                description: description.trim(),
                fields: fields
            })
        });
        
        if (!response.ok) {
            const error = await response.text();
            throw new Error(error);
        }
        
        showToast('Schema created successfully!', 'success');
        bootstrap.Modal.getInstance(document.getElementById('createSchemaModal')).hide();
        document.getElementById('create-schema-form').reset();
        document.getElementById('schema-fields').innerHTML = '';
        addField(); // Add one default field
        loadSchemas();
    } catch (error) {
        console.error('Error creating schema:', error);
        showToast('Failed to create schema: ' + error.message, 'error');
    }
}

// Utility Functions
function escapeHtml(text) {
    const div = document.createElement('div');
    div.textContent = text;
    return div.innerHTML;
}

function formatFileSize(bytes) {
    if (bytes === 0) return '0 Bytes';
    const k = 1024;
    const sizes = ['Bytes', 'KB', 'MB', 'GB'];
    const i = Math.floor(Math.log(bytes) / Math.log(k));
    return parseFloat((bytes / Math.pow(k, i)).toFixed(2)) + ' ' + sizes[i];
}

function showToast(message, type = 'info') {
    const toast = document.getElementById('toast');
    const toastBody = document.getElementById('toast-body');
    const toastHeader = toast.querySelector('.toast-header i');
    
    toastBody.textContent = message;
    
    // Update icon based on type
    toastHeader.className = `fas me-2 ${
        type === 'success' ? 'fa-check-circle text-success' :
        type === 'error' ? 'fa-exclamation-circle text-danger' :
        'fa-info-circle text-primary'
    }`;
    
    const bsToast = new bootstrap.Toast(toast);
    bsToast.show();
}

// Placeholder functions for future implementation
function editSchema(id) {
    showToast('Edit functionality coming soon', 'info');
}

function deleteSchema(id) {
    if (confirm('Are you sure you want to delete this schema?')) {
        showToast('Delete functionality coming soon', 'info');
    }
}

function downloadFile(id) {
    window.open(`${API_BASE_URL}/files/${id}/download`, '_blank');
}

function deleteFile(id) {
    if (confirm('Are you sure you want to delete this file?')) {
        showToast('Delete functionality coming soon', 'info');
    }
}
