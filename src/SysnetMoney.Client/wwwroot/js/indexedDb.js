window.sysnetDb = {
    dbName: 'SysnetMoneyDb',
    version: 4,
    _db: null,

    open: function () {
        if (this._db) {
            return Promise.resolve(true);
        }

        return new Promise((resolve, reject) => {
            const request = indexedDB.open(this.dbName, this.version);

            request.onupgradeneeded = (event) => {
                const db = event.target.result;

                if (!db.objectStoreNames.contains('currencies')) {
                    const store = db.createObjectStore('currencies', { keyPath: 'id' });
                    store.createIndex('code', 'code', { unique: false });
                    store.createIndex('isArchived', 'isArchived', { unique: false });
                }

                if (!db.objectStoreNames.contains('userProfile')) {
                    db.createObjectStore('userProfile', { keyPath: 'id' });
                }

                if (!db.objectStoreNames.contains('accounts')) {
                    const store = db.createObjectStore('accounts', { keyPath: 'id' });
                    store.createIndex('currencyCode', 'currencyCode', { unique: false });
                    store.createIndex('isArchived', 'isArchived', { unique: false });
                }

                if (!db.objectStoreNames.contains('categories')) {
                    const store = db.createObjectStore('categories', { keyPath: 'id' });
                    store.createIndex('kind', 'kind', { unique: false });
                    store.createIndex('parentCategoryId', 'parentCategoryId', { unique: false });
                    store.createIndex('isArchived', 'isArchived', { unique: false });
                }

                if (!db.objectStoreNames.contains('payees')) {
                    const store = db.createObjectStore('payees', { keyPath: 'id' });
                    store.createIndex('isArchived', 'isArchived', { unique: false });
                }

                if (!db.objectStoreNames.contains('transactions')) {
                    const store = db.createObjectStore('transactions', { keyPath: 'id' });
                    store.createIndex('accountId', 'accountId', { unique: false });
                    store.createIndex('destinationAccountId', 'destinationAccountId', { unique: false });
                    store.createIndex('categoryId', 'categoryId', { unique: false });
                    store.createIndex('payeeId', 'payeeId', { unique: false });
                    store.createIndex('date', 'date', { unique: false });
                    store.createIndex('scheduledTransactionId', 'scheduledTransactionId', { unique: false });
                }

                if (!db.objectStoreNames.contains('scheduledTransactions')) {
                    const store = db.createObjectStore('scheduledTransactions', { keyPath: 'id' });
                    store.createIndex('nextRunDate', 'nextRunDate', { unique: false });
                    store.createIndex('isActive', 'isActive', { unique: false });
                    store.createIndex('accountId', 'accountId', { unique: false });
                }

                if (!db.objectStoreNames.contains('budgets')) {
                    const store = db.createObjectStore('budgets', { keyPath: 'id' });
                    store.createIndex('categoryId', 'categoryId', { unique: false });
                    store.createIndex('year', 'year', { unique: false });
                    store.createIndex('month', 'month', { unique: false });
                    store.createIndex('currencyCode', 'currencyCode', { unique: false });
                }

                if (!db.objectStoreNames.contains('shoppingItems')) {
                    const store = db.createObjectStore('shoppingItems', { keyPath: 'id' });
                    store.createIndex('isChecked', 'isChecked', { unique: false });
                    store.createIndex('currencyCode', 'currencyCode', { unique: false });
                    store.createIndex('sortOrder', 'sortOrder', { unique: false });
                }
            };

            request.onsuccess = (event) => {
                this._db = event.target.result;
                this._db.onversionchange = () => {
                    this._db.close();
                    this._db = null;
                };
                resolve(true);
            };

            request.onerror = (event) => {
                reject(event.target.error ? event.target.error.message : 'Error al abrir IndexedDB.');
            };
        });
    },

    getAll: async function (storeName) {
        await this.open();
        return new Promise((resolve, reject) => {
            const tx = this._db.transaction(storeName, 'readonly');
            const store = tx.objectStore(storeName);
            const request = store.getAll();

            request.onsuccess = () => resolve(request.result || []);
            request.onerror = (e) => reject(e.target.error ? e.target.error.message : 'Error al leer registros.');
        });
    },

    getById: async function (storeName, id) {
        await this.open();
        return new Promise((resolve, reject) => {
            const tx = this._db.transaction(storeName, 'readonly');
            const store = tx.objectStore(storeName);
            const request = store.get(id);

            request.onsuccess = () => resolve(request.result || null);
            request.onerror = (e) => reject(e.target.error ? e.target.error.message : 'Error al obtener registro.');
        });
    },

    upsert: async function (storeName, item) {
        await this.open();
        return new Promise((resolve, reject) => {
            const tx = this._db.transaction(storeName, 'readwrite');
            const store = tx.objectStore(storeName);
            const request = store.put(item);

            request.onsuccess = () => resolve(true);
            request.onerror = (e) => reject(e.target.error ? e.target.error.message : 'Error al guardar registro.');
        });
    },

    put: async function (storeName, item) {
        return this.upsert(storeName, item);
    },

    upsertMany: async function (storeName, items) {
        await this.open();
        return new Promise((resolve, reject) => {
            const tx = this._db.transaction(storeName, 'readwrite');
            const store = tx.objectStore(storeName);

            tx.oncomplete = () => resolve(true);
            tx.onerror = (e) => reject(e.target.error ? e.target.error.message : 'Error al guardar lote.');

            for (const item of (items || [])) {
                store.put(item);
            }
        });
    },

    deleteById: async function (storeName, id) {
        await this.open();
        return new Promise((resolve, reject) => {
            const tx = this._db.transaction(storeName, 'readwrite');
            const store = tx.objectStore(storeName);
            const request = store.delete(id);

            request.onsuccess = () => resolve(true);
            request.onerror = (e) => reject(e.target.error ? e.target.error.message : 'Error al eliminar registro.');
        });
    },

    delete: async function (storeName, id) {
        return this.deleteById(storeName, id);
    },

    clearStore: async function (storeName) {
        await this.open();
        return new Promise((resolve, reject) => {
            const tx = this._db.transaction(storeName, 'readwrite');
            const store = tx.objectStore(storeName);
            const request = store.clear();

            request.onsuccess = () => resolve(true);
            request.onerror = (e) => reject(e.target.error ? e.target.error.message : 'Error al limpiar el almacén.');
        });
    }
};

window.sysnetBackup = {
    downloadJson: function (fileName, jsonContent) {
        const blob = new Blob([jsonContent], { type: 'application/json;charset=utf-8' });
        const url = URL.createObjectURL(blob);
        const anchor = document.createElement('a');
        anchor.href = url;
        anchor.download = fileName;
        document.body.appendChild(anchor);
        anchor.click();
        document.body.removeChild(anchor);
        URL.revokeObjectURL(url);
    }
};