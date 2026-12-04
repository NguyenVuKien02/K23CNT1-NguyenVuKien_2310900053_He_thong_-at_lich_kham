(function () {
    'use strict';

    function createEl(tag, className, text) {
        var el = document.createElement(tag);
        if (className) {
            el.className = className;
        }
        if (typeof text === 'string') {
            el.textContent = text;
        }
        return el;
    }

    function initTuChoiModal() {
        var modalEl = document.getElementById('pkTuChoiLichModal');
        if (!modalEl) {
            return;
        }

        var form = document.getElementById('pkTuChoiLichForm');
        var idInput = document.getElementById('tuChoiLichHenId');
        var returnToInput = document.getElementById('tuChoiReturnTo');
        var filterNgayInput = document.getElementById('tuChoiFilterNgayHen');
        var filterDoctorInput = document.getElementById('tuChoiFilterDoctorId');
        var filterStatusInput = document.getElementById('tuChoiFilterTrangThai');
        var filterKeywordInput = document.getElementById('tuChoiFilterTuKhoa');
        var filterPageInput = document.getElementById('tuChoiFilterPage');
        var summaryEl = document.getElementById('pkTuChoiSummary');
        var reasonInput = document.getElementById('tuChoiLyDoInput');
        var errorEl = document.getElementById('pkTuChoiLyDoError');

        modalEl.addEventListener('show.bs.modal', function (event) {
            var trigger = event.relatedTarget;
            if (!trigger) {
                return;
            }

            idInput.value = trigger.dataset.lichHenId || '';
            returnToInput.value = trigger.dataset.returnTo || 'LichHen';
            filterNgayInput.value = trigger.dataset.filterNgay || '';
            filterDoctorInput.value = trigger.dataset.filterDoctor || '';
            filterStatusInput.value = trigger.dataset.filterStatus || '';
            filterKeywordInput.value = trigger.dataset.filterKeyword || '';
            filterPageInput.value = trigger.dataset.filterPage || '1';
            summaryEl.textContent = trigger.dataset.summary || '—';

            reasonInput.value = '';
            reasonInput.classList.remove('is-invalid');
            if (errorEl) {
                errorEl.classList.add('d-none');
            }
        });

        modalEl.addEventListener('shown.bs.modal', function () {
            reasonInput.focus();
        });

        if (form) {
            form.addEventListener('submit', function (event) {
                var val = (reasonInput.value || '').trim();
                if (!val) {
                    event.preventDefault();
                    reasonInput.classList.add('is-invalid');
                    if (errorEl) {
                        errorEl.classList.remove('d-none');
                    }
                    reasonInput.focus();
                } else {
                    reasonInput.classList.remove('is-invalid');
                    if (errorEl) {
                        errorEl.classList.add('d-none');
                    }
                }
            });
        }
    }

    function initWalkInForm() {
        var root = document.getElementById('pkWalkInRoot');
        if (!root) {
            return;
        }

        var searchUrl = root.dataset.searchPatientUrl;
        var doctorsUrl = root.dataset.doctorsUrl;
        var slotsUrl = root.dataset.slotsUrl;
        var todayIso = root.dataset.today || '';

        var modeExistingRadio = document.getElementById('pkModeExistingPatient');
        var modeNewRadio = document.getElementById('pkModeNewPatient');
        var existingPanel = document.getElementById('pkExistingPatientPanel');
        var newPanel = document.getElementById('pkNewPatientPanel');

        var patientIdInput = document.getElementById('inputPatientId');
        var searchInput = document.getElementById('pkPatientSearchInput');
        var searchBtn = document.getElementById('pkPatientSearchBtn');
        var searchResults = document.getElementById('pkPatientSearchResults');
        var selectedBox = document.getElementById('pkSelectedPatientBox');
        var clearSelectedBtn = document.getElementById('pkClearSelectedPatientBtn');

        var specialtySelect = document.getElementById('walkInSpecialtyId');
        var doctorSelect = document.getElementById('walkInDoctorId');
        var dateInput = document.getElementById('walkInNgayHen');
        var checkInCheckbox = document.getElementById('walkInCheckInNgay');
        var checkInHint = document.getElementById('pkCheckInNgayHint');

        var scheduleIdInput = document.getElementById('walkInLichLamViecId');
        var slotInput = document.getElementById('walkInGioBatDau');
        var slotsContainer = document.getElementById('pkWalkInSlotsContainer');
        var slotsLoading = document.getElementById('pkWalkInSlotsLoading');

        var reasonTextarea = document.getElementById('LyDoKham');
        var reasonCounter = document.getElementById('pkWalkInReasonCount');

        var searchTimer = null;

        function togglePatientMode() {
            var useExisting = modeExistingRadio && modeExistingRadio.checked;
            if (existingPanel) {
                existingPanel.classList.toggle('d-none', !useExisting);
            }
            if (newPanel) {
                newPanel.classList.toggle('d-none', useExisting);
            }
        }

        function updateCheckInAvailability() {
            if (!dateInput || !checkInCheckbox) {
                return;
            }
            var isToday = dateInput.value === todayIso;
            checkInCheckbox.disabled = !isToday;
            if (!isToday) {
                checkInCheckbox.checked = false;
            }
            if (checkInHint) {
                checkInHint.classList.toggle('d-none', isToday);
            }
        }

        function setSelectedPatient(item) {
            if (!patientIdInput || !selectedBox) {
                return;
            }

            patientIdInput.value = String(item.id);
            document.getElementById('pkSelPatientCode').textContent = item.patientCode || '';
            document.getElementById('pkSelPatientName').textContent = item.fullName || '';
            document.getElementById('pkSelPatientPhone').textContent = item.phone || 'Chưa có SĐT';
            document.getElementById('pkSelPatientCccd').textContent = item.identityNumber || 'Chưa có CCCD';
            selectedBox.classList.remove('d-none');

            if (searchResults) {
                searchResults.innerHTML = '';
            }
        }

        function clearSelectedPatient() {
            if (patientIdInput) {
                patientIdInput.value = '';
            }
            if (selectedBox) {
                selectedBox.classList.add('d-none');
            }
            if (searchInput) {
                searchInput.focus();
            }
        }

        function renderPatientResults(items) {
            if (!searchResults) {
                return;
            }

            searchResults.innerHTML = '';
            if (!items || items.length === 0) {
                var empty = createEl('div', 'alert alert-light border small text-muted mb-0 mt-2');
                empty.textContent = 'Không tìm thấy bệnh nhân phù hợp. Bạn có thể chuyển sang "Tạo bệnh nhân mới".';
                searchResults.appendChild(empty);
                return;
            }

            var list = createEl('div', 'list-group mt-2');
            items.forEach(function (item) {
                var btn = createEl('button', 'list-group-item list-group-item-action text-start');
                btn.type = 'button';

                var topRow = createEl('div', 'd-flex justify-content-between align-items-center gap-2');
                var left = createEl('div', 'fw-semibold text-dark');
                left.textContent = item.fullName + ' (' + item.patientCode + ')';
                topRow.appendChild(left);

                var badge = createEl(
                    'span',
                    'badge rounded-pill ' + (item.coTaiKhoan ? 'text-bg-primary' : 'text-bg-secondary'),
                    item.coTaiKhoan ? 'Có tài khoản' : 'Tại quầy');
                topRow.appendChild(badge);
                btn.appendChild(topRow);

                var metaParts = [];
                if (item.phone) {
                    metaParts.push('SĐT: ' + item.phone);
                }
                if (item.identityNumber) {
                    metaParts.push('CCCD: ' + item.identityNumber);
                }
                if (item.dateOfBirth) {
                    metaParts.push('NS: ' + item.dateOfBirth);
                }
                if (item.maHoSo) {
                    metaParts.push('HS: ' + item.maHoSo);
                }

                var metaEl = createEl('div', 'small text-muted mt-1', metaParts.join(' • ') || 'Chưa có thông tin bổ sung');
                btn.appendChild(metaEl);

                btn.addEventListener('click', function () {
                    setSelectedPatient(item);
                });

                list.appendChild(btn);
            });

            searchResults.appendChild(list);
        }

        function executePatientSearch() {
            if (!searchInput || !searchUrl) {
                return;
            }

            var keyword = (searchInput.value || '').trim();
            if (!keyword) {
                if (searchResults) {
                    searchResults.innerHTML = '';
                }
                return;
            }

            fetch(searchUrl + '?tuKhoa=' + encodeURIComponent(keyword), {
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            })
                .then(function (resp) { return resp.json(); })
                .then(function (data) {
                    if (data && data.success) {
                        renderPatientResults(data.items || []);
                    }
                })
                .catch(function () {
                    if (searchResults) {
                        searchResults.innerHTML = '<div class="small text-danger mt-2">Không thể tìm kiếm bệnh nhân lúc này.</div>';
                    }
                });
        }

        function clearSelectedSlot() {
            if (scheduleIdInput) {
                scheduleIdInput.value = '0';
            }
            if (slotInput) {
                slotInput.value = '';
            }
        }

        function renderSlots(slots) {
            if (!slotsContainer) {
                return;
            }

            slotsContainer.innerHTML = '';
            var doctorId = doctorSelect ? parseInt(doctorSelect.value || '0', 10) : 0;
            var ngay = dateInput ? dateInput.value : '';

            if (!doctorId || !ngay) {
                var emptyPrompt = createEl('div', 'p-3 rounded border bg-light text-muted small');
                emptyPrompt.textContent = 'Vui lòng chọn bác sĩ và ngày khám để xem danh sách khung giờ còn trống.';
                slotsContainer.appendChild(emptyPrompt);
                return;
            }

            if (!slots || slots.length === 0) {
                var noSlot = createEl('div', 'p-3 rounded border bg-light text-muted small');
                noSlot.textContent = 'Bác sĩ không còn khung giờ trống vào ngày đã chọn.';
                slotsContainer.appendChild(noSlot);
                return;
            }

            var groups = {};
            var groupOrder = [];
            slots.forEach(function (s) {
                if (!groups[s.tenCa]) {
                    groups[s.tenCa] = [];
                    groupOrder.push(s.tenCa);
                }
                groups[s.tenCa].push(s);
            });

            var selectedTime = slotInput ? slotInput.value : '';

            groupOrder.forEach(function (shiftName) {
                var groupBox = createEl('div', 'mb-3');
                var label = createEl('div', 'small fw-semibold text-muted mb-2', shiftName);
                groupBox.appendChild(label);

                var grid = createEl('div', 'd-flex flex-wrap gap-2');
                groups[shiftName].forEach(function (slot) {
                    var isSelected = slot.gioBatDau === selectedTime;
                    var btn = createEl('button', 'btn pk-slot-btn' + (isSelected ? ' active' : ''), slot.khungGio);
                    btn.type = 'button';
                    btn.setAttribute('aria-pressed', isSelected ? 'true' : 'false');
                    btn.dataset.lichLamViecId = String(slot.lichLamViecId);
                    btn.dataset.gioBatDau = slot.gioBatDau;

                    btn.addEventListener('click', function () {
                        slotsContainer.querySelectorAll('.pk-slot-btn').forEach(function (other) {
                            other.classList.remove('active');
                            other.setAttribute('aria-pressed', 'false');
                        });
                        btn.classList.add('active');
                        btn.setAttribute('aria-pressed', 'true');
                        if (scheduleIdInput) {
                            scheduleIdInput.value = btn.dataset.lichLamViecId || '0';
                        }
                        if (slotInput) {
                            slotInput.value = btn.dataset.gioBatDau || '';
                        }
                    });

                    grid.appendChild(btn);
                });

                groupBox.appendChild(grid);
                slotsContainer.appendChild(groupBox);
            });
        }

        function loadSlots() {
            if (!doctorSelect || !dateInput || !slotsUrl) {
                return;
            }

            var doctorId = parseInt(doctorSelect.value || '0', 10);
            var ngay = dateInput.value;

            if (!doctorId || !ngay) {
                renderSlots([]);
                return;
            }

            if (slotsLoading) {
                slotsLoading.classList.remove('d-none');
            }

            fetch(slotsUrl + '?doctorId=' + encodeURIComponent(doctorId) + '&ngay=' + encodeURIComponent(ngay), {
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            })
                .then(function (resp) { return resp.json(); })
                .then(function (data) {
                    if (slotsLoading) {
                        slotsLoading.classList.add('d-none');
                    }
                    if (data && data.success) {
                        renderSlots(data.items || []);
                    } else {
                        renderSlots([]);
                    }
                })
                .catch(function () {
                    if (slotsLoading) {
                        slotsLoading.classList.add('d-none');
                    }
                    if (slotsContainer) {
                        slotsContainer.innerHTML = '<div class="small text-danger">Không thể tải khung giờ trống.</div>';
                    }
                });
        }

        if (modeExistingRadio) {
            modeExistingRadio.addEventListener('change', togglePatientMode);
        }
        if (modeNewRadio) {
            modeNewRadio.addEventListener('change', togglePatientMode);
        }
        if (clearSelectedBtn) {
            clearSelectedBtn.addEventListener('click', clearSelectedPatient);
        }
        if (searchBtn) {
            searchBtn.addEventListener('click', executePatientSearch);
        }
        if (searchInput) {
            searchInput.addEventListener('input', function () {
                clearTimeout(searchTimer);
                searchTimer = setTimeout(executePatientSearch, 300);
            });
            searchInput.addEventListener('keydown', function (e) {
                if (e.key === 'Enter') {
                    e.preventDefault();
                    executePatientSearch();
                }
            });
        }

        if (specialtySelect && doctorSelect && doctorsUrl) {
            specialtySelect.addEventListener('change', function () {
                var specialtyId = specialtySelect.value || '';
                clearSelectedSlot();

                fetch(doctorsUrl + '?specialtyId=' + encodeURIComponent(specialtyId), {
                    headers: { 'X-Requested-With': 'XMLHttpRequest' }
                })
                    .then(function (resp) { return resp.json(); })
                    .then(function (data) {
                        doctorSelect.innerHTML = '';
                        var defaultOpt = document.createElement('option');
                        defaultOpt.value = '';
                        defaultOpt.textContent = '-- Chọn bác sĩ --';
                        doctorSelect.appendChild(defaultOpt);

                        if (data && data.success && Array.isArray(data.items)) {
                            data.items.forEach(function (d) {
                                var opt = document.createElement('option');
                                opt.value = String(d.id);
                                opt.textContent = d.text;
                                doctorSelect.appendChild(opt);
                            });
                        }

                        renderSlots([]);
                    });
            });
        }

        if (doctorSelect) {
            doctorSelect.addEventListener('change', function () {
                clearSelectedSlot();
                loadSlots();
            });
        }

        if (dateInput) {
            dateInput.addEventListener('change', function () {
                clearSelectedSlot();
                updateCheckInAvailability();
                loadSlots();
            });
        }

        if (reasonTextarea && reasonCounter) {
            var updateCount = function () {
                reasonCounter.textContent = String((reasonTextarea.value || '').length);
            };
            reasonTextarea.addEventListener('input', updateCount);
            updateCount();
        }

        togglePatientMode();
        updateCheckInAvailability();
    }

    document.addEventListener('DOMContentLoaded', function () {
        initTuChoiModal();
        initWalkInForm();
    });
})();
