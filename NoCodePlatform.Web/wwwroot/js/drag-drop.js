/**
 * Drag & Drop UI Builder
 * Bootstrap bileşenlerini sürükle-bırak ile canvas'a ekleme
 */

class DragDropBuilder {
    constructor(canvasId, paletteId) {
        this.canvas = document.getElementById(canvasId);
        this.palette = document.getElementById(paletteId);
        
        if (!this.canvas) return;

        this.components = [];
        this.selectedComponent = null;
        this.dragging = false;
        this.draggedElement = null;

        this.init();
    }

    init() {
        // Palette öğeleri için drag eventi
        if (this.palette) {
            const componentItems = this.palette.querySelectorAll('.component-item');
            componentItems.forEach(item => {
                item.setAttribute('draggable', 'true');
                item.addEventListener('dragstart', (e) => this.onDragStart(e));
            });
        }

        // Canvas drop eventi
        this.canvas.addEventListener('dragover', (e) => this.onDragOver(e));
        this.canvas.addEventListener('drop', (e) => this.onDrop(e));
        this.canvas.addEventListener('click', (e) => this.onCanvasClick(e));

        this.render();
    }

    onDragStart(e) {
        const componentType = e.target.dataset.component;
        e.dataTransfer.setData('component', componentType);
        e.dataTransfer.effectAllowed = 'copy';
    }

    onDragOver(e) {
        e.preventDefault();
        e.dataTransfer.dropEffect = 'copy';
    }

    onDrop(e) {
        e.preventDefault();
        const componentType = e.dataTransfer.getData('component');
        
        if (!componentType) return;

        // Mouse pozisyonunu al
        const rect = this.canvas.getBoundingClientRect();
        const x = e.clientX - rect.left;
        const y = e.clientY - rect.top;

        // Yeni bileşen oluştur
        this.addComponent(componentType, x, y);
    }

    addComponent(type, x, y) {
        const component = {
            id: Date.now(),
            type: type,
            x: x,
            y: y,
            width: 200,
            height: 40,
            text: this.getDefaultText(type),
            style: {}
        };

        this.components.push(component);
        this.render();
        return component;
    }

    getDefaultText(type) {
        const defaults = {
            'button': 'Düğme',
            'text': 'Metin',
            'input': 'Giriş Alanı',
            'table': 'Tablo',
            'image': 'Resim',
            'video': 'Video'
        };
        return defaults[type] || 'Bileşen';
    }

    render() {
        // Canvas içeriğini temizle ve bileşenleri HTML olarak ekle
        const componentsHtml = this.components.map(comp => this.renderComponent(comp)).join('');
        
        // Canvas içine ekle (sadece preview için)
        if (this.canvas.querySelector('.component-preview')) {
            this.canvas.querySelector('.component-preview').innerHTML = componentsHtml;
        }
    }

    renderComponent(component) {
        let html = '';
        
        switch (component.type) {
            case 'button':
                html = `<button class="btn btn-primary" style="position: absolute; left: ${component.x}px; top: ${component.y}px;">${component.text}</button>`;
                break;
            case 'text':
                html = `<p style="position: absolute; left: ${component.x}px; top: ${component.y}px; color: #FFFFFF;">${component.text}</p>`;
                break;
            case 'input':
                html = `<input type="text" class="form-control" placeholder="${component.text}" style="position: absolute; left: ${component.x}px; top: ${component.y}px; width: ${component.width}px;">`;
                break;
            default:
                html = `<div style="position: absolute; left: ${component.x}px; top: ${component.y}px; padding: 10px; background: #243647; color: #FFF; border-radius: 4px;">${component.text}</div>`;
        }

        return html;
    }

    onCanvasClick(e) {
        const rect = this.canvas.getBoundingClientRect();
        const x = e.clientX - rect.left;
        const y = e.clientY - rect.top;

        // Tıklanan bileşeni bul
        for (let i = this.components.length - 1; i >= 0; i--) {
            const comp = this.components[i];
            if (x >= comp.x && x <= comp.x + comp.width &&
                y >= comp.y && y <= comp.y + comp.height) {
                this.selectedComponent = comp;
                console.log('Seçili bileşen:', comp);
                return;
            }
        }

        this.selectedComponent = null;
    }

    // JSON'a dönüştür
    toJSON() {
        return JSON.stringify({
            components: this.components
        }, null, 2);
    }

    // JSON'dan yükle
    loadFromJSON(json) {
        try {
            const data = JSON.parse(json);
            this.components = data.components || [];
            this.render();
        } catch (e) {
            console.error('JSON yüklenemedi:', e);
        }
    }

    // HTML export
    exportHTML() {
        let html = '<div class="container">\n';
        this.components.forEach(comp => {
            html += '  ' + this.renderComponent(comp).replace('position: absolute;', '') + '\n';
        });
        html += '</div>';
        return html;
    }
}

// Global değişken olarak export et
window.DragDropBuilder = DragDropBuilder;

