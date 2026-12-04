(function () {
    'use strict';

    function formatMoney(amount) {
        var num = Number(amount) || 0;
        return num.toLocaleString('vi-VN') + ' đ';
    }

    function formatDisplayDate(isoDate) {
        if (!isoDate) {
            return '';
        }

        var parts = isoDate.split('-');
        if (parts.length !== 3) {
            return isoDate;
        }

        return parts[2] + '/' + parts[1] + '/' + parts[0];
    }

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

    function initBookingFlow() {
        var root = document.getElementById('pkBookingFlow');
        if (!root) {
            return;
        }

        var mode = root.dataset.mode || 'book'; // 'book' (3 steps) or 'reschedule'
        var doctorsUrl = root.dataset.doctorsUrl;
        var slotsUrl = root.dataset.slotsUrl;

        var form = document.getElementById('pkBookingForm');
        var inputSpecialty = document.getElementById('inputSpecialtyId');
        var inputDoctor = document.getElementById('inputDoctorId');
        var inputSchedule = document.getElementById('inputLichLamViecId');
        var inputNgay = document.getElementById('inputNgayHen');
        var inputGio = document.getElementById('inputGioBatDau');
        var datePicker = document.getElementById('pkNgayKhamPicker');

        var doctorsContainer = document.getElementById('pkDoctorsContainer');
        var doctorsLoading = document.getElementById('pkDoctorsLoading');
        var slotsContainer = document.getElementById('pkSlotsContainer');
        var slotsLoading = document.getElementById('pkSlotsLoading');
        var selectedSpecialtyBadge = document.getElementById('pkSelectedSpecialtyName');

        var stepPanels = [
            document.getElementById('pkStepPanel1'),
            document.getElementById('pkStepPanel2'),
            document.getElementById('pkStepPanel3')
        ];
        var stepPills = [
            document.getElementById('pkStepPill1'),
            document.getElementById('pkStepPill2'),
            document.getElementById('pkStepPill3')
        ];

        var btnToStep1 = document.getElementById('btnBackToStep1');
        var btnToStep2 = document.getElementById('btnBackToStep2');
        var btnGoStep2 = document.getElementById('btnGoStep2');
        var btnGoStep3 = document.getElementById('btnGoStep3');
        var btnSubmit = document.getElementById('btnSubmitBooking');

        var specialtySearch = document.getElementById('pkSpecialtySearch');
        var reasonTextarea = document.getElementById('LyDoKham');
        var reasonCount = document.getElementById('pkReasonCharCount');

        var state = {
            step: parseInt(root.dataset.initialStep || '1', 10),
            specialtyId: parseInt(inputSpecialty.value || '0', 10) || 0,
            specialtyName: root.dataset.initialSpecialtyName || '',
            doctorId: parseInt(inputDoctor.value || '0', 10) || 0,
            doctorName: root.dataset.initialDoctorName || '',
            doctorFee: root.dataset.initialDoctorFee || '',
            ngay: inputNgay.value || root.dataset.defaultDate || '',
            lichLamViecId: parseInt(inputSchedule.value || '0', 10) || 0,
            gioBatDau: inputGio.value || '',
            khungGioText: root.dataset.initialSlotText || '',
            tenCa: root.dataset.initialShiftName || ''
        };

        function updateHiddenInputs() {
            inputSpecialty.value = state.specialtyId > 0 ? String(state.specialtyId) : '';
            inputDoctor.value = state.doctorId > 0 ? String(state.doctorId) : '';
            inputSchedule.value = state.lichLamViecId > 0 ? String(state.lichLamViecId) : '0';
            inputNgay.value = state.ngay || '';
            inputGio.value = state.gioBatDau || '';
        }

        function updateSummary() {
            var map = {
                pkSummarySpecialty: state.specialtyName || '—',
                pkSummaryDoctor: state.doctorName || '—',
                pkSummaryFee: state.doctorFee || '—',
                pkSummaryDate: formatDisplayDate(state.ngay) || '—',
                pkSummarySlot: state.khungGioText ? (state.tenCa ? state.tenCa + ' (' + state.khungGioText + ')' : state.khungGioText) : '—'
            };

            Object.keys(map).forEach(function (id) {
                var el = document.getElementById(id);
                if (el) {
                    el.textContent = map[id];
                }
            });

            if (selectedSpecialtyBadge && state.specialtyName) {
                selectedSpecialtyBadge.textContent = state.specialtyName;
            }
        }

        function setStep(stepNumber) {
            if (mode !== 'book') {
                updateSummary();
                return;
            }

            state.step = stepNumber;
            stepPanels.forEach(function (panel, idx) {
                if (!panel) {
                    return;
                }
                panel.classList.toggle('d-none', idx + 1 !== stepNumber);
            });

            stepPills.forEach(function (pill, idx) {
                if (!pill) {
                    return;
                }
                var num = idx + 1;
                pill.classList.remove('is-active', 'is-completed');
                if (num === stepNumber) {
                    pill.classList.add('is-active');
                    pill.setAttribute('aria-current', 'step');
                } else {
                    pill.removeAttribute('aria-current');
                    if (num < stepNumber) {
                        pill.classList.add('is-completed');
                    }
                }

                if (num === 2) {
                    pill.disabled = state.specialtyId <= 0;
                } else if (num === 3) {
                    pill.disabled = state.specialtyId <= 0 || state.doctorId <= 0 || !state.ngay || !state.gioBatDau;
                }
            });

            if (btnGoStep2) {
                btnGoStep2.disabled = state.specialtyId <= 0;
            }
            if (btnGoStep3) {
                btnGoStep3.disabled = state.doctorId <= 0 || !state.ngay || !state.gioBatDau;
            }

            updateSummary();
            root.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }

        function clearSlotSelection() {
            state.lichLamViecId = 0;
            state.gioBatDau = '';
            state.khungGioText = '';
            state.tenCa = '';
            updateHiddenInputs();
            if (btnGoStep3) {
                btnGoStep3.disabled = true;
            }
        }

        function highlightSelectedSpecialty() {
            document.querySelectorAll('[data-specialty-card]').forEach(function (card) {
                var id = parseInt(card.dataset.specialtyId || '0', 10);
                var selected = id === state.specialtyId;
                card.classList.toggle('is-selected', selected);
                card.setAttribute('aria-pressed', selected ? 'true' : 'false');
            });
            if (btnGoStep2) {
                btnGoStep2.disabled = state.specialtyId <= 0;
            }
        }

        function highlightSelectedDate() {
            document.querySelectorAll('[data-date-chip]').forEach(function (chip) {
                var selected = chip.dataset.date === state.ngay;
                chip.classList.toggle('is-selected', selected);
                chip.setAttribute('aria-pressed', selected ? 'true' : 'false');
            });
            if (datePicker && state.ngay) {
                datePicker.value = state.ngay;
            }
        }

        function renderEmptyBox(container, iconClass, title, subtitle) {
            container.innerHTML = '';
            var box = createEl('div', 'text-center py-4 px-3 rounded border bg-light text-muted');
            var icon = createEl('i', 'bi ' + iconClass + ' fs-2 d-block mb-2 opacity-50');
            icon.setAttribute('aria-hidden', 'true');
            var h = createEl('div', 'fw-semibold text-dark small mb-1', title);
            var p = createEl('div', 'small mb-0', subtitle);
            box.appendChild(icon);
            box.appendChild(h);
            box.appendChild(p);
            container.appendChild(box);
        }

        function renderDoctors(doctors) {
            doctorsContainer.innerHTML = '';
            if (!doctors || doctors.length === 0) {
                renderEmptyBox(
                    doctorsContainer,
                    'bi-person-x',
                    'Chưa có bác sĩ hoạt động',
                    'Chuyên khoa này hiện chưa có bác sĩ tiếp nhận đặt lịch.');
                return;
            }

            var list = createEl('div', 'd-flex flex-column gap-2');
            doctors.forEach(function (doc) {
                var isSelected = doc.id === state.doctorId;
                var btn = createEl('button', 'pk-selectable-card' + (isSelected ? ' is-selected' : ''));
                btn.type = 'button';
                btn.dataset.doctorCard = 'true';
                btn.dataset.doctorId = String(doc.id);
                btn.dataset.doctorName = doc.displayName;
                btn.dataset.doctorFee = doc.consultationFeeFormatted || formatMoney(doc.consultationFee);
                btn.setAttribute('aria-pressed', isSelected ? 'true' : 'false');

                var row = createEl('div', 'd-flex align-items-center gap-3');

                if (doc.avatarUrl) {
                    var img = document.createElement('img');
                    img.src = doc.avatarUrl;
                    img.alt = 'Ảnh ' + doc.displayName;
                    img.className = 'pk-doctor-avatar flex-shrink-0';
                    img.style.width = '52px';
                    img.style.height = '52px';
                    row.appendChild(img);
                } else {
                    var avatar = createEl('div', 'pk-doctor-avatar pk-doctor-avatar-fallback flex-shrink-0', doc.initials || 'BS');
                    avatar.style.width = '52px';
                    avatar.style.height = '52px';
                    avatar.style.fontSize = '1rem';
                    avatar.setAttribute('aria-hidden', 'true');
                    row.appendChild(avatar);
                }

                var info = createEl('div', 'flex-grow-1 min-w-0');
                var nameEl = createEl('div', 'fw-bold text-dark text-truncate', doc.displayName);
                info.appendChild(nameEl);

                var meta = createEl('div', 'd-flex flex-wrap align-items-center gap-2 small text-muted mt-1');
                if (doc.experienceYears && doc.experienceYears > 0) {
                    meta.appendChild(createEl('span', '', doc.experienceYears + ' năm KN'));
                    meta.appendChild(createEl('span', '', '•'));
                }
                if (doc.soLuotDanhGia > 0) {
                    var starSpan = createEl('span', 'text-warning fw-semibold');
                    var starIcon = createEl('i', 'bi bi-star-fill me-1');
                    starIcon.setAttribute('aria-hidden', 'true');
                    starSpan.appendChild(starIcon);
                    starSpan.appendChild(document.createTextNode(doc.diemDanhGiaTrungBinh + ' (' + doc.soLuotDanhGia + ')'));
                    meta.appendChild(starSpan);
                    meta.appendChild(createEl('span', '', '•'));
                }
                var feeSpan = createEl('span', 'fw-semibold text-primary', doc.consultationFeeFormatted || formatMoney(doc.consultationFee));
                meta.appendChild(feeSpan);

                info.appendChild(meta);
                row.appendChild(info);

                var check = createEl('span', 'pk-selectable-check');
                var checkIcon = createEl('i', 'bi bi-check-lg');
                checkIcon.setAttribute('aria-hidden', 'true');
                check.appendChild(checkIcon);
                row.appendChild(check);

                btn.appendChild(row);
                list.appendChild(btn);
            });

            doctorsContainer.appendChild(list);
        }

        function renderSlots(slots) {
            slotsContainer.innerHTML = '';
            if (!state.doctorId) {
                renderEmptyBox(
                    slotsContainer,
                    'bi-person-check',
                    'Chưa chọn bác sĩ',
                    'Vui lòng chọn bác sĩ bên cạnh để xem các khung giờ khám còn trống.');
                return;
            }

            if (!slots || slots.length === 0) {
                renderEmptyBox(
                    slotsContainer,
                    'bi-calendar-x',
                    'Không có khung giờ trống',
                    'Bác sĩ chưa có lịch làm việc hoặc đã kín chỗ vào ngày ' + formatDisplayDate(state.ngay) + '. Vui lòng chọn ngày khác.');
                return;
            }

            var grouped = {};
            var order = [];
            slots.forEach(function (s) {
                if (!grouped[s.tenCa]) {
                    grouped[s.tenCa] = [];
                    order.push(s.tenCa);
                }
                grouped[s.tenCa].push(s);
            });

            var wrapper = createEl('div', 'd-flex flex-column gap-3');
            order.forEach(function (shiftName) {
                var groupBox = createEl('div', '');
                var header = createEl('div', 'small fw-semibold text-muted mb-2 d-flex align-items-center gap-1');
                var clock = createEl('i', 'bi bi-clock text-primary');
                clock.setAttribute('aria-hidden', 'true');
                header.appendChild(clock);
                header.appendChild(document.createTextNode(shiftName));
                groupBox.appendChild(header);

                var grid = createEl('div', 'pk-slot-grid');
                grouped[shiftName].forEach(function (slot) {
                    var isSelected = state.gioBatDau === slot.gioBatDau;
                    var btn = createEl('button', 'btn pk-slot-btn' + (isSelected ? ' active' : ''));
                    btn.type = 'button';
                    btn.dataset.slotBtn = 'true';
                    btn.dataset.lichLamViecId = String(slot.lichLamViecId);
                    btn.dataset.gioBatDau = slot.gioBatDau;
                    btn.dataset.khungGio = slot.khungGio;
                    btn.dataset.tenCa = slot.tenCa;
                    btn.setAttribute('aria-pressed', isSelected ? 'true' : 'false');
                    btn.textContent = slot.khungGio;
                    grid.appendChild(btn);
                });

                groupBox.appendChild(grid);
                wrapper.appendChild(groupBox);
            });

            slotsContainer.appendChild(wrapper);
        }

        function fetchDoctors(specialtyId) {
            if (!specialtyId || !doctorsUrl) {
                return;
            }

            if (doctorsLoading) {
                doctorsLoading.classList.remove('d-none');
            }
            doctorsContainer.innerHTML = '';

            fetch(doctorsUrl + '?specialtyId=' + encodeURIComponent(specialtyId), {
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            })
                .then(function (resp) { return resp.json(); })
                .then(function (data) {
                    if (!data || !data.success) {
                        renderEmptyBox(doctorsContainer, 'bi-exclamation-circle', 'Không thể tải bác sĩ', (data && data.message) || 'Vui lòng thử lại.');
                        return;
                    }
                    renderDoctors(data.items || []);
                })
                .catch(function () {
                    renderEmptyBox(doctorsContainer, 'bi-wifi-off', 'Lỗi kết nối', 'Không thể tải danh sách bác sĩ. Vui lòng thử lại.');
                })
                .finally(function () {
                    if (doctorsLoading) {
                        doctorsLoading.classList.add('d-none');
                    }
                });
        }

        function fetchSlots(doctorId, ngay) {
            if (!doctorId || !ngay || !slotsUrl) {
                renderSlots([]);
                return;
            }

            if (slotsLoading) {
                slotsLoading.classList.remove('d-none');
            }
            slotsContainer.innerHTML = '';

            var url = slotsUrl + '?doctorId=' + encodeURIComponent(doctorId) + '&ngay=' + encodeURIComponent(ngay);
            fetch(url, {
                headers: { 'X-Requested-With': 'XMLHttpRequest' }
            })
                .then(function (resp) { return resp.json(); })
                .then(function (data) {
                    if (!data || !data.success) {
                        renderEmptyBox(slotsContainer, 'bi-exclamation-circle', 'Không thể tải khung giờ', (data && data.message) || 'Vui lòng thử lại.');
                        return;
                    }
                    renderSlots(data.items || []);
                })
                .catch(function () {
                    renderEmptyBox(slotsContainer, 'bi-wifi-off', 'Lỗi kết nối', 'Không thể tải khung giờ trống. Vui lòng thử lại.');
                })
                .finally(function () {
                    if (slotsLoading) {
                        slotsLoading.classList.add('d-none');
                    }
                });
        }

        // Specialty search filter
        if (specialtySearch) {
            specialtySearch.addEventListener('input', function () {
                var q = specialtySearch.value.trim().toLowerCase();
                document.querySelectorAll('[data-specialty-item]').forEach(function (col) {
                    var name = (col.dataset.specialtySearch || '').toLowerCase();
                    col.classList.toggle('d-none', q.length > 0 && name.indexOf(q) === -1);
                });
            });
        }

        // Specialty selection
        document.addEventListener('click', function (event) {
            var card = event.target.closest('[data-specialty-card]');
            if (!card) {
                return;
            }

            var newId = parseInt(card.dataset.specialtyId || '0', 10);
            var newName = card.dataset.specialtyName || '';
            if (!newId) {
                return;
            }

            var changed = newId !== state.specialtyId;
            state.specialtyId = newId;
            state.specialtyName = newName;
            if (changed) {
                state.doctorId = 0;
                state.doctorName = '';
                state.doctorFee = '';
                clearSlotSelection();
                renderSlots([]);
                fetchDoctors(newId);
            }

            updateHiddenInputs();
            highlightSelectedSpecialty();
            if (mode === 'book') {
                setStep(2);
            } else {
                updateSummary();
            }
        });

        // Doctor selection (delegated)
        doctorsContainer.addEventListener('click', function (event) {
            var card = event.target.closest('[data-doctor-card]');
            if (!card) {
                return;
            }

            var newDocId = parseInt(card.dataset.doctorId || '0', 10);
            if (!newDocId) {
                return;
            }

            state.doctorId = newDocId;
            state.doctorName = card.dataset.doctorName || '';
            state.doctorFee = card.dataset.doctorFee || '';

            document.querySelectorAll('[data-doctor-card]').forEach(function (el) {
                var active = parseInt(el.dataset.doctorId || '0', 10) === newDocId;
                el.classList.toggle('is-selected', active);
                el.setAttribute('aria-pressed', active ? 'true' : 'false');
            });

            clearSlotSelection();
            updateHiddenInputs();
            updateSummary();
            fetchSlots(state.doctorId, state.ngay);
        });

        // Date quick-pick chips
        document.addEventListener('click', function (event) {
            var chip = event.target.closest('[data-date-chip]');
            if (!chip) {
                return;
            }

            var newDate = chip.dataset.date || '';
            if (!newDate || newDate === state.ngay) {
                return;
            }

            state.ngay = newDate;
            clearSlotSelection();
            highlightSelectedDate();
            updateHiddenInputs();
            updateSummary();
            fetchSlots(state.doctorId, state.ngay);
        });

        // Native date picker
        if (datePicker) {
            datePicker.addEventListener('change', function () {
                var newDate = datePicker.value;
                if (!newDate) {
                    return;
                }

                if (datePicker.min && newDate < datePicker.min) {
                    newDate = datePicker.min;
                    datePicker.value = newDate;
                }

                state.ngay = newDate;
                clearSlotSelection();
                highlightSelectedDate();
                updateHiddenInputs();
                updateSummary();
                fetchSlots(state.doctorId, state.ngay);
            });
        }

        // Slot button selection (delegated)
        slotsContainer.addEventListener('click', function (event) {
            var btn = event.target.closest('[data-slot-btn]');
            if (!btn) {
                return;
            }

            state.lichLamViecId = parseInt(btn.dataset.lichLamViecId || '0', 10);
            state.gioBatDau = btn.dataset.gioBatDau || '';
            state.khungGioText = btn.dataset.khungGio || '';
            state.tenCa = btn.dataset.tenCa || '';

            slotsContainer.querySelectorAll('[data-slot-btn]').forEach(function (el) {
                var active = el === btn;
                el.classList.toggle('active', active);
                el.setAttribute('aria-pressed', active ? 'true' : 'false');
            });

            updateHiddenInputs();
            updateSummary();

            if (btnGoStep3) {
                btnGoStep3.disabled = false;
            }
            if (btnSubmit && mode === 'reschedule') {
                btnSubmit.disabled = false;
            }
        });

        // Stepper navigation
        stepPills.forEach(function (pill, idx) {
            if (!pill) {
                return;
            }
            pill.addEventListener('click', function () {
                var target = idx + 1;
                if (target === 1) {
                    setStep(1);
                } else if (target === 2 && state.specialtyId > 0) {
                    setStep(2);
                } else if (target === 3 && state.specialtyId > 0 && state.doctorId > 0 && state.ngay && state.gioBatDau) {
                    setStep(3);
                }
            });
        });

        if (btnGoStep2) {
            btnGoStep2.addEventListener('click', function () {
                if (state.specialtyId > 0) {
                    setStep(2);
                }
            });
        }
        if (btnToStep1) {
            btnToStep1.addEventListener('click', function () {
                setStep(1);
            });
        }
        if (btnGoStep3) {
            btnGoStep3.addEventListener('click', function () {
                if (state.doctorId > 0 && state.ngay && state.gioBatDau) {
                    setStep(3);
                }
            });
        }
        if (btnToStep2) {
            btnToStep2.addEventListener('click', function () {
                setStep(2);
            });
        }

        // Reason character counter & quick-symptom chips
        if (reasonTextarea && reasonCount) {
            var syncCharCount = function () {
                reasonCount.textContent = reasonTextarea.value.length + '/500';
            };
            syncCharCount();
            reasonTextarea.addEventListener('input', syncCharCount);

            document.querySelectorAll('[data-symptom-chip]').forEach(function (chip) {
                chip.addEventListener('click', function () {
                    var text = chip.dataset.symptomChip || '';
                    if (!text) {
                        return;
                    }
                    var current = reasonTextarea.value.trim();
                    if (!current) {
                        reasonTextarea.value = text;
                    } else if (current.toLowerCase().indexOf(text.toLowerCase()) === -1) {
                        var candidate = current + ', ' + text.toLowerCase();
                        if (candidate.length <= 500) {
                            reasonTextarea.value = candidate;
                        }
                    }
                    syncCharCount();
                    reasonTextarea.focus();
                });
            });
        }

        // Prevent double submission
        if (form && btnSubmit) {
            form.addEventListener('submit', function (event) {
                if (state.specialtyId <= 0 || state.doctorId <= 0 || !state.ngay || !state.gioBatDau) {
                    event.preventDefault();
                    return;
                }
                btnSubmit.disabled = true;
            });
        }

        highlightSelectedSpecialty();
        highlightSelectedDate();
        updateHiddenInputs();
        setStep(state.step);
    }

    function initCancelAppointmentModal() {
        var modalEl = document.getElementById('pkHuyLichModal');
        if (!modalEl || typeof bootstrap === 'undefined' || !bootstrap.Modal) {
            return;
        }

        var idInput = document.getElementById('huyLichHenId');
        var returnToInput = document.getElementById('huyReturnTo');
        var summaryEl = document.getElementById('pkHuyLichSummary');
        var reasonInput = document.getElementById('huyLyDoInput');
        var errorEl = document.getElementById('pkHuyLyDoError');
        var form = document.getElementById('pkHuyLichForm');

        modalEl.addEventListener('show.bs.modal', function (event) {
            var trigger = event.relatedTarget;
            if (!trigger) {
                return;
            }

            if (idInput) {
                idInput.value = trigger.dataset.lichHenId || '';
            }
            if (returnToInput) {
                returnToInput.value = trigger.dataset.returnTo || 'Index';
            }
            if (summaryEl) {
                var ma = trigger.dataset.maLichHen || '';
                var bs = trigger.dataset.doctorName || '';
                var thoiGian = trigger.dataset.thoiGian || '';
                summaryEl.textContent = ma + ' — ' + bs + ' (' + thoiGian + ')';
            }
            if (reasonInput) {
                reasonInput.value = '';
                reasonInput.classList.remove('is-invalid');
            }
            if (errorEl) {
                errorEl.classList.add('d-none');
            }
        });

        if (form && reasonInput) {
            form.addEventListener('submit', function (event) {
                var val = reasonInput.value.trim();
                if (!val) {
                    event.preventDefault();
                    reasonInput.classList.add('is-invalid');
                    if (errorEl) {
                        errorEl.textContent = 'Vui lòng nhập lý do hủy lịch hẹn.';
                        errorEl.classList.remove('d-none');
                    }
                    reasonInput.focus();
                    return;
                }

                if (val.length > 300) {
                    event.preventDefault();
                    reasonInput.classList.add('is-invalid');
                    if (errorEl) {
                        errorEl.textContent = 'Lý do hủy không được vượt quá 300 ký tự.';
                        errorEl.classList.remove('d-none');
                    }
                    reasonInput.focus();
                }
            });
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        initBookingFlow();
        initCancelAppointmentModal();
    });
})();
