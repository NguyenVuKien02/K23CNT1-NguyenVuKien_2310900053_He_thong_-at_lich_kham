(function () {
    'use strict';

    function initTabUrlSync() {
        var tabButtons = document.querySelectorAll('#pkPhieuKhamTabs [data-pk-tab]');
        if (!tabButtons.length || !window.history || !window.history.replaceState) {
            return;
        }

        tabButtons.forEach(function (btn) {
            btn.addEventListener('shown.bs.tab', function () {
                var tabKey = btn.dataset.pkTab;
                if (!tabKey) {
                    return;
                }

                var url = new URL(window.location.href);
                url.searchParams.set('tab', tabKey);
                window.history.replaceState({}, '', url.toString());
            });
        });
    }

    function initMedicineStockHint() {
        var select = document.getElementById('pkMedicineSelect');
        var qtyInput = document.getElementById('pkMedicineQtyInput');
        var hint = document.getElementById('pkMedicineStockHint');

        if (!select || !qtyInput || !hint) {
            return;
        }

        function updateHint() {
            var opt = select.options[select.selectedIndex];
            if (!opt || !opt.value) {
                hint.className = 'small mt-1 d-none';
                hint.textContent = '';
                return;
            }

            var stock = parseInt(opt.dataset.stock || '0', 10);
            var unit = opt.dataset.unit || '';
            var qty = parseInt(qtyInput.value || '0', 10);

            if (stock <= 0) {
                hint.className = 'small mt-1 text-danger fw-semibold';
                hint.textContent = 'Thuốc này hiện đã hết tồn kho (còn 0 ' + unit + ').';
            } else if (qty > stock) {
                hint.className = 'small mt-1 text-danger fw-semibold';
                hint.textContent = 'Cảnh báo: Số lượng vượt tồn kho (còn ' + stock + ' ' + unit + ').';
            } else {
                hint.className = 'small mt-1 text-muted';
                hint.textContent = 'Tồn kho hiện tại: ' + stock + ' ' + unit + '.';
            }
        }

        select.addEventListener('change', updateHint);
        qtyInput.addEventListener('input', updateHint);
        updateHint();
    }

    function initEditThuocModal() {
        var modalEl = document.getElementById('pkEditThuocModal');
        if (!modalEl) {
            return;
        }

        document.addEventListener('click', function (event) {
            var btn = event.target.closest('.pk-edit-thuoc-btn');
            if (!btn) {
                return;
            }

            document.getElementById('pkEditThuocId').value = btn.dataset.id || '';
            document.getElementById('pkEditThuocName').textContent = btn.dataset.name || '';
            document.getElementById('pkEditThuocStockInfo').textContent =
                'Tồn kho hiện tại: ' + (btn.dataset.stock || '0') + ' ' + (btn.dataset.unit || '');
            document.getElementById('pkEditThuocSoLuong').value = btn.dataset.soluong || '1';
            document.getElementById('pkEditThuocSoNgayDung').value = btn.dataset.songaydung || '';
            document.getElementById('pkEditThuocLieuDung').value = btn.dataset.lieudung || '';
            document.getElementById('pkEditThuocCachDung').value = btn.dataset.cachdung || '';
            document.getElementById('pkEditThuocGhiChu').value = btn.dataset.ghichu || '';
        });
    }

    function initKetQuaDichVuModal() {
        var modalEl = document.getElementById('pkKetQuaDichVuModal');
        if (!modalEl) {
            return;
        }

        document.addEventListener('click', function (event) {
            var btn = event.target.closest('.pk-ketqua-dichvu-btn');
            if (!btn) {
                return;
            }

            document.getElementById('pkKqDichVuId').value = btn.dataset.id || '';
            document.getElementById('pkKqDichVuName').textContent = btn.dataset.name || '';
            document.getElementById('pkKqNoiDung').value = btn.dataset.ketqua || '';
            document.getElementById('pkKqFile').value = btn.dataset.fileketqua || '';
        });
    }

    function initUnsavedDraftWarning() {
        var infoForm = document.getElementById('pkThongTinKhamForm');
        var unsavedBadge = document.getElementById('pkUnsavedBadge');
        var hoanTatBtn = document.getElementById('pkHoanTatBtn');

        if (!infoForm) {
            return;
        }

        var isDirty = false;
        var baseConfirmMessage = hoanTatBtn ? (hoanTatBtn.dataset.confirm || '') : '';

        function markDirty() {
            if (isDirty) {
                return;
            }
            isDirty = true;
            if (unsavedBadge) {
                unsavedBadge.classList.remove('d-none');
            }
            if (hoanTatBtn) {
                hoanTatBtn.dataset.confirm =
                    'Lưu ý: Tab "Thông tin khám" có thay đổi chưa nhấn "Lưu nháp" và sẽ không được lưu khi bấm Hoàn tất. ' +
                    baseConfirmMessage;
            }
        }

        infoForm.querySelectorAll('input, textarea, select').forEach(function (el) {
            el.addEventListener('input', markDirty);
            el.addEventListener('change', markDirty);
        });
    }

    document.addEventListener('DOMContentLoaded', function () {
        initTabUrlSync();
        initMedicineStockHint();
        initEditThuocModal();
        initKetQuaDichVuModal();
        initUnsavedDraftWarning();
    });
})();
