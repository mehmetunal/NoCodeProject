/**
 * Diagram Canvas - HTML5 Canvas tabanlı diyagram editörü
 * Sürükle-bırak ile tablo ve ilişki oluşturma
 */

class DiagramCanvas {
    constructor(canvasId) {
        this.canvas = document.getElementById(canvasId);
        if (!this.canvas) return;

        this.ctx = this.canvas.getContext('2d');
        this.tables = [];
        this.connections = [];
        this.selectedTable = null;
        this.dragging = false;
        this.offsetX = 0;
        this.offsetY = 0;
        this.scale = 1;
        this.connecting = false;
        this.connectionStart = null;
        this.connectionEnd = null;
        this.connectionMode = false;

        this.init();
    }

    init() {
        // Canvas boyutunu ayarla
        this.resizeCanvas();
        window.addEventListener('resize', () => this.resizeCanvas());

        // Mouse event'leri
        this.canvas.addEventListener('mousedown', (e) => this.onMouseDown(e));
        this.canvas.addEventListener('mousemove', (e) => this.onMouseMove(e));
        this.canvas.addEventListener('mouseup', (e) => this.onMouseUp(e));
        this.canvas.addEventListener('wheel', (e) => this.onWheel(e));

        // İlk çizim
        this.render();
    }

    resizeCanvas() {
        const rect = this.canvas.parentElement.getBoundingClientRect();
        this.canvas.width = rect.width;
        this.canvas.height = Math.max(800, rect.height);
        this.render();
    }

    // Tablo ekle
    addTable(name, x, y, columns = []) {
        const table = {
            id: Date.now(),
            name: name,
            x: x,
            y: y,
            width: 200,
            height: 50 + (columns.length * 30),
            columns: columns
        };
        this.tables.push(table);
        this.render();
        return table;
    }

    // Tablo çiz
    drawTable(table) {
        const ctx = this.ctx;

        // Tablo gövdesi
        ctx.fillStyle = '#1A2633';
        ctx.strokeStyle = '#334D66';
        ctx.lineWidth = 1;
        ctx.fillRect(table.x, table.y, table.width, table.height);
        ctx.strokeRect(table.x, table.y, table.width, table.height);

        // Tablo başlığı
        ctx.fillStyle = '#243647';
        ctx.fillRect(table.x, table.y, table.width, 40);

        // Tablo adı
        ctx.fillStyle = '#FFFFFF';
        ctx.font = 'bold 14px Inter';
        ctx.textAlign = 'left';
        ctx.fillText(table.name, table.x + 10, table.y + 25);

        // Kolonlar
        let yOffset = 40;
        table.columns.forEach(column => {
            ctx.fillStyle = '#91ADC9';
            ctx.font = '12px Inter';
            ctx.fillText(`${column.name} : ${column.type}`, table.x + 10, table.y + yOffset + 20);
            yOffset += 30;
        });

        // Seçili tablo vurgusu
        if (this.selectedTable && this.selectedTable.id === table.id) {
            ctx.strokeStyle = '#1273D4';
            ctx.lineWidth = 2;
            ctx.strokeRect(table.x - 2, table.y - 2, table.width + 4, table.height + 4);
        }
    }

    // İlişki çizgisi çiz
    drawConnection(connection) {
        const ctx = this.ctx;
        const fromTable = this.tables.find(t => t.id === connection.from);
        const toTable = this.tables.find(t => t.id === connection.to);

        if (!fromTable || !toTable) return;

        ctx.strokeStyle = connection.type === 'one-to-many' ? '#4CAF50' : '#2196F3';
        ctx.lineWidth = 2;
        ctx.setLineDash(connection.type === 'one-to-many' ? [5, 5] : []);

        const fromX = fromTable.x + fromTable.width / 2;
        const fromY = fromTable.y + fromTable.height;
        const toX = toTable.x + toTable.width / 2;
        const toY = toTable.y;

        ctx.beginPath();
        ctx.moveTo(fromX, fromY);
        ctx.lineTo(toX, toY);
        ctx.stroke();

        // İlişki tipini göster
        const midX = (fromX + toX) / 2;
        const midY = (fromY + toY) / 2;

        ctx.fillStyle = connection.type === 'one-to-many' ? '#4CAF50' : '#2196F3';
        ctx.fillRect(midX - 15, midY - 8, 30, 16);

        ctx.fillStyle = '#FFFFFF';
        ctx.font = '10px Inter';
        ctx.textAlign = 'center';
        ctx.fillText(connection.type === 'one-to-many' ? '1:N' : '1:1', midX, midY + 3);

        ctx.setLineDash([]);
    }

    // Canvas'ı temizle ve yeniden çiz
    render() {
        const ctx = this.ctx;

        // Temizle
        ctx.fillStyle = '#121A21';
        ctx.fillRect(0, 0, this.canvas.width, this.canvas.height);

        // Grid çiz (opsiyonel)
        this.drawGrid();

        // İlişkileri çiz
        this.connections.forEach(conn => {
            this.drawConnection(conn);
        });

        // Tabloları çiz
        this.tables.forEach(table => this.drawTable(table));
    }

    // Grid çiz
    drawGrid() {
        const ctx = this.ctx;
        const gridSize = 20;
        ctx.strokeStyle = '#1A2633';
        ctx.lineWidth = 1;

        for (let x = 0; x < this.canvas.width; x += gridSize) {
            ctx.beginPath();
            ctx.moveTo(x, 0);
            ctx.lineTo(x, this.canvas.height);
            ctx.stroke();
        }

        for (let y = 0; y < this.canvas.height; y += gridSize) {
            ctx.beginPath();
            ctx.moveTo(0, y);
            ctx.lineTo(this.canvas.width, y);
            ctx.stroke();
        }
    }

    // Mouse event handlers
    onMouseDown(e) {
        const rect = this.canvas.getBoundingClientRect();
        const x = e.clientX - rect.left;
        const y = e.clientY - rect.top;

        // İlişki oluşturma modu aktifse
        if (this.connectionMode) {
            const clickedTable = this.getTableAt(x, y);
            if (clickedTable) {
                if (!this.connecting) {
                    this.connecting = true;
                    this.connectionStart = clickedTable;
                    this.selectedTable = clickedTable;
                    alert(`İlk tablo seçildi: ${clickedTable.name}\nŞimdi ikinci tabloya tıklayın.`);
                } else if (this.connectionStart && clickedTable.id !== this.connectionStart.id) {
                    this.connectionEnd = clickedTable;
                    this.createConnection();
                } else if (clickedTable.id === this.connectionStart.id) {
                    alert('Aynı tabloyu seçtiniz. Farklı bir tablo seçin.');
                }
                this.render();
                return;
            }
        }

        // Tablo seçimi kontrol et
        for (let i = this.tables.length - 1; i >= 0; i--) {
            const table = this.tables[i];
            if (x >= table.x && x <= table.x + table.width &&
                y >= table.y && y <= table.y + table.height) {
                this.selectedTable = table;
                this.dragging = true;
                this.offsetX = x - table.x;
                this.offsetY = y - table.y;
                this.render();
                return;
            }
        }

        this.selectedTable = null;
        this.render();
    }

    onMouseMove(e) {
        if (!this.dragging || !this.selectedTable) return;

        const rect = this.canvas.getBoundingClientRect();
        const x = e.clientX - rect.left;
        const y = e.clientY - rect.top;

        this.selectedTable.x = x - this.offsetX;
        this.selectedTable.y = y - this.offsetY;

        this.render();
    }

    onMouseUp(e) {
        this.dragging = false;
    }

    onWheel(e) {
        e.preventDefault();
        // Zoom özelliği (gelecekte implementasyon)
    }

    // JSON'a dönüştür
    toJSON() {
        return JSON.stringify({
            tables: this.tables,
            connections: this.connections
        }, null, 2);
    }

    // JSON'dan yükle
    loadFromJSON(json) {
        try {
            const data = JSON.parse(json);
            this.tables = data.tables || [];
            this.connections = data.connections || [];
            this.render();
        } catch (e) {
            console.error('JSON yüklenemedi:', e);
        }
    }

    // Belirli koordinatlarda tablo bul
    getTableAt(x, y) {
        for (let i = this.tables.length - 1; i >= 0; i--) {
            const table = this.tables[i];
            if (x >= table.x && x <= table.x + table.width &&
                y >= table.y && y <= table.y + table.height) {
                return table;
            }
        }
        return null;
    }

    // İlişki oluştur
    createConnection() {
        if (this.connectionStart && this.connectionEnd) {
            // Kolon seçimi için modal oluştur
            this.showColumnSelectionModal();
        }
    }

    // Kolon seçimi modal'ını göster
    showColumnSelectionModal() {
        // Modal HTML'i oluştur
        const modalHtml = `
            <div class="modal fade" id="columnSelectionModal" tabindex="-1" aria-labelledby="columnSelectionModalLabel" aria-hidden="true">
                <div class="modal-dialog">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title" id="columnSelectionModalLabel">İlişki Detayları</h5>
                            <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                        </div>
                        <div class="modal-body">
                            <div class="mb-3">
                                <label class="form-label">İlişki Tipi:</label>
                                <select class="form-select" id="connectionType">
                                    <option value="one-to-many">One-to-Many (1:N)</option>
                                    <option value="one-to-one">One-to-One (1:1)</option>
                                </select>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Kaynak Tablo: ${this.connectionStart.name}</label>
                                <select class="form-select" id="fromColumn">
                                    ${this.connectionStart.columns.map(col => `<option value="${col.name}">${col.name}</option>`).join('')}
                                </select>
                            </div>
                            <div class="mb-3">
                                <label class="form-label">Hedef Tablo: ${this.connectionEnd.name}</label>
                                <select class="form-select" id="toColumn">
                                    ${this.connectionEnd.columns.map(col => `<option value="${col.name}">${col.name}</option>`).join('')}
                                </select>
                            </div>
                        </div>
                        <div class="modal-footer">
                            <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">İptal</button>
                            <button type="button" class="btn btn-primary" onclick="confirmConnection()">İlişki Oluştur</button>
                        </div>
                    </div>
                </div>
            </div>
        `;

        // Modal'ı DOM'a ekle
        document.body.insertAdjacentHTML('beforeend', modalHtml);

        // Modal'ı göster
        const modal = new bootstrap.Modal(document.getElementById('columnSelectionModal'));
        modal.show();

        // Modal kapatıldığında temizle
        const modalElement = document.getElementById('columnSelectionModal');
        modalElement.addEventListener('hidden.bs.modal', function () {
            this.remove();
            if (window.diagram) {
                window.diagram.stopConnectionMode();
            }
        });
    }

    // İlişki oluşturma modunu sıfırla
    resetConnection() {
        this.connecting = false;
        this.connectionStart = null;
        this.connectionEnd = null;
    }

    // İlişki oluşturma modunu başlat
    startConnectionMode() {
        this.connectionMode = true;
        this.resetConnection();
    }

    // İlişki oluşturma modunu durdur
    stopConnectionMode() {
        this.connectionMode = false;
        this.resetConnection();
    }

    // İlişki sil
    deleteConnection(connectionId) {
        this.connections = this.connections.filter(conn => conn.id !== connectionId);
        this.render();
    }

    // İlişkiyi onayla ve oluştur
    confirmConnection() {
        const connectionType = document.getElementById('connectionType').value;
        const fromColumn = document.getElementById('fromColumn').value;
        const toColumn = document.getElementById('toColumn').value;

        const connection = {
            id: Date.now(),
            from: this.connectionStart.id,
            to: this.connectionEnd.id,
            fromColumn: fromColumn,
            toColumn: toColumn,
            type: connectionType
        };

        this.connections.push(connection);
        this.stopConnectionMode();
        this.render();

        // Modal'ı kapat
        const modal = bootstrap.Modal.getInstance(document.getElementById('columnSelectionModal'));
        if (modal) {
            modal.hide();
        }

        // Başarı mesajı
        alert(`İlişki başarıyla oluşturuldu!\n${this.connectionStart.name}.${fromColumn} → ${this.connectionEnd.name}.${toColumn} (${connectionType === 'one-to-many' ? '1:N' : '1:1'})`);
    }
}

// Global değişken olarak export et
window.DiagramCanvas = DiagramCanvas;

// Global fonksiyon olarak export et
window.confirmConnection = function () {
    if (window.diagram) {
        window.diagram.confirmConnection();
    }
};

