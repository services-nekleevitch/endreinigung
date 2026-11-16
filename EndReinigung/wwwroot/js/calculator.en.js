// Zürich Endreinigung — multi-step calculator (vanilla JS state machine)
// Keep pricing in sync with EndReinigung/Services/PriceCalculator.cs

(function () {
    'use strict';

    const ROOT = document.getElementById('calculator');
    if (!ROOT) return;

    // ===== Price data (mirror of PriceCalculator.cs) =====
    const APARTMENT_PRICES = {
        '1': 500, '1.5': 550, '2': 600, '2.5': 650, '3': 800, '3.5': 850,
        '4': 920, '4.5': 970, '5': 1100, '5.5': 1150, '6': 1300, '6.5': 1350
    };
    const HOUSE_PRICES = {
        '3': 1299, '3.5': 1799, '4': 1599, '4.5': 2099, '5': 1899, '5.5': 2399,
        '6': 2199, '6.5': 2699, '7': 2399, '7.5': 2899, '8': 2599, '8.5': 3099
    };
    const TOGGLE_PRICES = { basement: 50 };
    const COUNTABLE_PRICES = {
        balcony: 45, utility_balcony: 35, bath: 65, wc: 40,
        carpet: 120, balcony_pressure: 50, garage_pressure: 65
    };
    const EXTRA_LABELS = {
        basement: 'Attic / storage room',
        balcony: 'Extra balcony / terrace',
        utility_balcony: 'Secondary balcony',
        bath: 'Extra bathrooms',
        wc: 'Separate WC',
        carpet: 'Carpet shampoo cleaning',
        balcony_pressure: 'Balcony / terrace pressure washing',
        garage_pressure: 'Garage / carport pressure washing'
    };
    // C# property names for hidden inputs
    const COUNTABLE_FIELD = {
        balcony: 'Balcony', utility_balcony: 'UtilityBalcony', bath: 'Bath',
        wc: 'Wc', carpet: 'Carpet', balcony_pressure: 'BalconyPressure',
        garage_pressure: 'GaragePressure'
    };

    // ===== State =====
    const state = {
        step: 1,
        propertyType: 'apartment',
        selectedRoom: '',
        zipCode: '',
        selectedAddOns: new Set(),   // currently: just 'basement'
        extraCounts: {
            balcony: 0, utility_balcony: 0, bath: 0, wc: 0,
            carpet: 0, balcony_pressure: 0, garage_pressure: 0
        },
        cleaningDate: '',
        handoverDate: '',
        handoverTime: '',
        handoverNotFixed: false,
        paymentMethod: '',
        sameAsCustomer: false
    };

    // ===== Helpers =====
    const $ = (sel, ctx) => (ctx || ROOT).querySelector(sel);
    const $$ = (sel, ctx) => Array.from((ctx || ROOT).querySelectorAll(sel));

    function getActivePrices() {
        return state.propertyType === 'house' ? HOUSE_PRICES : APARTMENT_PRICES;
    }

    function getRoomLabel(value) {
        if (!value) return '';
        if (value.endsWith('.5')) return `${value} rooms`;
        const n = parseInt(value, 10);
        return `${n} ${n === 1 ? 'room' : 'rooms'}`;
    }

    function computeTotal() {
        const prices = getActivePrices();
        const base = prices[state.selectedRoom] || 0;
        let extras = 0;
        state.selectedAddOns.forEach((id) => { extras += TOGGLE_PRICES[id] || 0; });
        Object.keys(state.extraCounts).forEach((key) => {
            extras += (state.extraCounts[key] || 0) * (COUNTABLE_PRICES[key] || 0);
        });
        return base + extras;
    }

    // Mirror of PriceCalculator.getDefaultBathroomMapping
    function defaultBathMapping(roomValue) {
        const n = parseFloat(roomValue || '0');
        if (n <= 0) return { bath: 0, wc: 0 };
        if (n <= 3.5) return { bath: 1, wc: 0 };
        if (n <= 4.5) return { bath: 1, wc: 1 };
        if (n <= 6.5) return { bath: 2, wc: 1 };
        return { bath: 3, wc: 1 };
    }

    function formatDateDE(isoDate) {
        if (!isoDate) return '';
        const d = new Date(isoDate);
        if (isNaN(d.getTime())) return '';
        return d.toLocaleDateString('en-GB', { day: '2-digit', month: 'long', year: 'numeric' });
    }

    // ===== Rendering =====
    function renderStep() {
        $$('[data-step]').forEach((el) => {
            const s = parseInt(el.getAttribute('data-step'), 10);
            el.classList.toggle('hidden', s !== state.step);
        });
        renderProgress();
    }

    function renderProgress() {
        const shown = Math.min(state.step, 4);
        for (let i = 1; i <= 4; i++) {
            const btn = $(`[data-progress-step="${i}"]`);
            const label = $(`[data-progress-label="${i}"]`);
            if (!btn) continue;
            const isDone = i < state.step;
            const isCurrent = i === state.step;
            const isClickable = i < state.step && state.step <= 4;

            btn.classList.remove('bg-primary', 'text-primary-foreground', 'bg-border', 'text-muted-foreground', 'cursor-pointer', 'cursor-default', 'hover:scale-110', 'hover:shadow-md');
            if (isDone || isCurrent) {
                btn.classList.add('bg-primary', 'text-primary-foreground');
            } else {
                btn.classList.add('bg-border', 'text-muted-foreground');
            }
            if (isClickable) {
                btn.classList.add('cursor-pointer', 'hover:scale-110', 'hover:shadow-md');
                btn.disabled = false;
            } else {
                btn.classList.add('cursor-default');
                btn.disabled = true;
            }
            btn.innerHTML = isDone
                ? '<svg class="w-5 h-5" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" viewBox="0 0 24 24"><path d="M22 11.08V12a10 10 0 1 1-5.93-9.14"/><polyline points="22 4 12 14.01 9 11.01"/></svg>'
                : String(i);

            if (label) {
                label.classList.toggle('text-primary', isDone || isCurrent);
                label.classList.toggle('font-medium', isDone || isCurrent);
                label.classList.toggle('text-muted-foreground', !(isDone || isCurrent));
                label.classList.toggle('cursor-pointer', isClickable);
                label.classList.toggle('hover:underline', isClickable);
                label.disabled = !isClickable;
            }

            if (i < 4) {
                const bar = $(`[data-progress-bar="${i}"]`);
                if (bar) {
                    bar.classList.toggle('bg-primary', i < state.step);
                    bar.classList.toggle('bg-border', i >= state.step);
                }
            }
        }
    }

    function renderRoomGrid() {
        $$('[data-room-grid]').forEach((grid) => {
            const type = grid.getAttribute('data-room-grid');
            const show = type === state.propertyType;
            grid.classList.toggle('hidden', !show);
            grid.classList.toggle('grid', show);
        });

        $$('[data-room]').forEach((btn) => {
            const value = btn.getAttribute('data-room');
            const isSelected = value === state.selectedRoom;
            btn.classList.toggle('border-primary', isSelected && state.propertyType === 'apartment');
            btn.classList.toggle('bg-primary/10', isSelected && state.propertyType === 'apartment');
            btn.classList.toggle('border-booking-orange', isSelected && state.propertyType === 'house');
            btn.classList.toggle('bg-booking-orange/10', isSelected && state.propertyType === 'house');
            btn.classList.toggle('border-border', !isSelected);
            btn.classList.toggle('bg-card', !isSelected);
        });

        $$('[data-property-type]').forEach((btn) => {
            const type = btn.getAttribute('data-property-type');
            const isActive = type === state.propertyType;
            btn.classList.remove('border-primary', 'bg-primary/10', 'text-primary', 'border-booking-orange', 'bg-booking-orange/10', 'text-booking-orange', 'border-border', 'bg-card', 'text-muted-foreground');
            if (isActive && type === 'apartment') {
                btn.classList.add('border-primary', 'bg-primary/10', 'text-primary');
            } else if (isActive && type === 'house') {
                btn.classList.add('border-booking-orange', 'bg-booking-orange/10', 'text-booking-orange');
            } else {
                btn.classList.add('border-border', 'bg-card', 'text-muted-foreground');
            }
        });

        // Property icon in step 1 header
        const apartmentIcon = $('[data-property-icon="apartment"]');
        const houseIcon = $('[data-property-icon="house"]');
        if (apartmentIcon) apartmentIcon.classList.toggle('hidden', state.propertyType !== 'apartment');
        if (houseIcon) houseIcon.classList.toggle('hidden', state.propertyType !== 'house');

        const title = $('[data-label-size-title]');
        if (title) title.textContent = state.propertyType === 'house' ? 'Choose house size' : 'Choose apartment size';
    }

    function renderExtras() {
        // Toggle add-on (Estrich)
        $$('[data-extra-toggle]').forEach((card) => {
            const id = card.getAttribute('data-extra-toggle');
            const isActive = state.selectedAddOns.has(id);
            card.classList.toggle('border-booking-orange', isActive);
            card.classList.toggle('bg-booking-orange/10', isActive);
            card.classList.toggle('border-border', !isActive);
            card.classList.toggle('bg-card', !isActive);
            const check = $('[data-check]', card);
            if (check) {
                check.classList.toggle('bg-orange-500', isActive);
                check.classList.toggle('border-orange-500', isActive);
                check.classList.toggle('border-slate-300', !isActive);
                check.innerHTML = isActive ? '<svg class="w-3 h-3 text-white" fill="none" stroke="currentColor" stroke-width="3" viewBox="0 0 24 24"><polyline points="20 6 9 17 4 12"/></svg>' : '';
            }
        });

        // Countable extras
        $$('[data-extra-countable]').forEach((card) => {
            const key = card.getAttribute('data-extra-countable');
            const count = state.extraCounts[key] || 0;
            const isActive = count > 0;
            const price = parseInt(card.getAttribute('data-extra-price'), 10);

            card.classList.toggle('border-orange-500', isActive);
            card.classList.toggle('bg-orange-50', isActive);
            card.classList.toggle('border-slate-200', !isActive);
            card.classList.toggle('bg-white', !isActive);

            const check = $('[data-check]', card);
            if (check) {
                check.classList.toggle('bg-orange-500', isActive);
                check.classList.toggle('border-orange-500', isActive);
                check.classList.toggle('border-slate-300', !isActive);
                check.innerHTML = isActive ? '<svg class="w-3 h-3 text-white" fill="none" stroke="currentColor" stroke-width="3" viewBox="0 0 24 24"><polyline points="20 6 9 17 4 12"/></svg>' : '';
            }

            const counter = $('[data-extra-counter]', card);
            if (counter) {
                counter.classList.toggle('hidden', !isActive);
                counter.classList.toggle('flex', isActive);
            }

            $$('[data-count]', card).forEach((btn) => {
                const n = parseInt(btn.getAttribute('data-count'), 10);
                const isSel = n === count;
                btn.classList.toggle('bg-orange-500', isSel);
                btn.classList.toggle('text-white', isSel);
                btn.classList.toggle('bg-slate-100', !isSel);
                btn.classList.toggle('text-slate-700', !isSel);
                btn.classList.toggle('hover:bg-slate-200', !isSel);
            });

            const totalLbl = $('[data-extra-total]', card);
            if (totalLbl) totalLbl.textContent = `+CHF ${count * price}`;
        });
    }

    function renderStep2Summary() {
        const prices = getActivePrices();
        const price = prices[state.selectedRoom] || 0;
        const typeLabel = state.propertyType === 'house' ? 'House' : 'Apartment';
        const roomLabel = getRoomLabel(state.selectedRoom);

        const line = $('[data-summary-line]');
        if (line) line.textContent = `${typeLabel} • ${roomLabel} • CHF ${price}`;

        const apIcon = $('[data-summary-icon="apartment"]');
        const hsIcon = $('[data-summary-icon="house"]');
        if (apIcon) apIcon.classList.toggle('hidden', state.propertyType !== 'apartment');
        if (hsIcon) hsIcon.classList.toggle('hidden', state.propertyType !== 'house');

        const incl = $('[data-summary-incl]');
        if (incl) {
            const baths = 1 + (state.extraCounts.bath || 0);
            const wcs = state.extraCounts.wc || 0;
            const n = parseFloat(state.selectedRoom || '0');
            const balkone = 1 + (n >= 4 ? 1 : 0); // base balcony + auto-included Nebenbalkon for 4+ rooms
            const parts = [`<span class="font-bold text-booking-orange">${baths} ${baths === 1 ? 'bathroom' : 'bathrooms'}</span>`];
            if (wcs > 0) parts.push(`<span class="font-bold text-booking-orange">${wcs} WC</span>`);
            parts.push(`<span class="font-bold text-booking-orange">${balkone} ${balkone === 1 ? 'balcony' : 'balconies'}</span>`);
            // Join: all but last with ", ", last with " and "
            const last = parts.pop();
            incl.innerHTML = `Incl. ${parts.join(', ')} and ${last}`;
        }
    }

    function renderStep3() {
        const total = computeTotal();
        const totalEl = $('[data-price-total]');
        if (totalEl) totalEl.textContent = String(total);

        const list = $('[data-summary-list]');
        if (!list) return;

        const prices = getActivePrices();
        const base = prices[state.selectedRoom] || 0;
        const typeLabel = state.propertyType === 'house' ? 'House' : 'Apartment';
        let html = '';
        html += `<div class="flex justify-between"><span class="text-muted-foreground">${typeLabel}</span><span class="font-medium">${getRoomLabel(state.selectedRoom)}</span></div>`;
        html += `<div class="flex justify-between"><span class="text-muted-foreground">Base price</span><span class="font-medium">CHF ${base}</span></div>`;
        html += `<div class="flex justify-between"><span class="text-muted-foreground">Postcode</span><span class="font-medium">${state.zipCode}</span></div>`;

        const hasExtras = state.selectedAddOns.size > 0 || Object.values(state.extraCounts).some((c) => c > 0);
        if (hasExtras) {
            html += `<div class="pt-2 border-t border-border"><span class="text-muted-foreground">Extras</span><ul class="mt-1 space-y-1">`;
            state.selectedAddOns.forEach((id) => {
                html += `<li class="flex justify-between"><span class="text-muted-foreground">${EXTRA_LABELS[id]}</span><span class="font-medium">+CHF ${TOGGLE_PRICES[id]}</span></li>`;
            });
            Object.keys(state.extraCounts).forEach((key) => {
                const count = state.extraCounts[key];
                if (!count) return;
                const p = COUNTABLE_PRICES[key];
                const unit = key === 'carpet' ? ` (${count} ${count === 1 ? 'room' : 'rooms'})` : ` (${count}×)`;
                html += `<li class="flex justify-between"><span class="text-muted-foreground">${EXTRA_LABELS[key]}${unit}</span><span class="font-medium">+CHF ${count * p}</span></li>`;
            });
            html += `</ul></div>`;
        }
        html += `<div class="pt-2 border-t border-border flex justify-between font-semibold text-base"><span>Total</span><span class="text-cleaning-green">CHF ${total}</span></div>`;
        list.innerHTML = html;
    }

    function renderStep4Summary() {
        const total = computeTotal();
        const typeLabel = state.propertyType === 'house' ? 'House' : 'Apartment';
        const room = $('[data-booking-room]');
        if (room) room.textContent = `${typeLabel} • ${getRoomLabel(state.selectedRoom)}`;
        const dateEl = $('[data-booking-date]');
        if (dateEl) dateEl.textContent = state.cleaningDate ? formatDateDE(state.cleaningDate) : '—';
        const zipEl = $('[data-booking-zip]');
        if (zipEl) zipEl.textContent = state.zipCode;
        const totalEl = $('[data-booking-total]');
        if (totalEl) totalEl.textContent = String(total);
    }

    function renderAll() {
        renderStep();
        renderRoomGrid();
        renderExtras();
        if (state.step === 2) renderStep2Summary();
        if (state.step === 3) renderStep3();
        if (state.step === 4) renderStep4Summary();
    }

    // ===== Step navigation =====
    function goToStep(n) {
        state.step = n;
        renderAll();
        scrollToCalculator();
    }

    function scrollToCalculator() {
        const top = ROOT.getBoundingClientRect().top + window.pageYOffset - 80;
        window.scrollTo({ top, behavior: 'smooth' });
    }

    function validateStep1() {
        let ok = true;
        const roomErr = $('[data-room-error]');
        const zipErr = $('[data-zip-error]');

        if (!state.selectedRoom) {
            if (roomErr) { roomErr.textContent = 'Please select the number of rooms.'; roomErr.classList.remove('hidden'); }
            ok = false;
        } else if (roomErr) {
            roomErr.classList.add('hidden');
        }

        const zip = state.zipCode;
        if (!zip || zip.length !== 4) {
            if (zipErr) { zipErr.textContent = 'Please enter your 4-digit postcode.'; zipErr.classList.remove('hidden'); }
            ok = false;
        } else if (typeof window.isValidZurichPlz === 'function' && !window.isValidZurichPlz(zip)) {
            if (zipErr) { zipErr.textContent = 'This postcode is outside our service area (canton of Zurich).'; zipErr.classList.remove('hidden'); }
            ok = false;
        } else if (zipErr) {
            zipErr.classList.add('hidden');
        }
        return ok;
    }

    function validateStep3() {
        const cleaningErr = $('[data-cleaning-date-error]');
        const handoverErr = $('[data-handover-date-error]');
        let ok = true;

        if (!state.cleaningDate) {
            if (cleaningErr) { cleaningErr.textContent = 'Please choose a cleaning date.'; cleaningErr.classList.remove('hidden'); }
            ok = false;
        } else if (cleaningErr) {
            cleaningErr.classList.add('hidden');
        }

        if (state.handoverDate && state.cleaningDate && state.handoverDate < state.cleaningDate) {
            if (handoverErr) { handoverErr.textContent = 'The handover must be after the cleaning date.'; handoverErr.classList.remove('hidden'); }
            ok = false;
        } else if (handoverErr) {
            handoverErr.classList.add('hidden');
        }
        return ok;
    }

    // ===== Event wiring =====
    function wireStep1() {
        $$('[data-property-type]').forEach((btn) => {
            btn.addEventListener('click', () => {
                state.propertyType = btn.getAttribute('data-property-type');
                state.selectedRoom = '';
                renderRoomGrid();
            });
        });

        $$('[data-room]').forEach((btn) => {
            btn.addEventListener('click', () => {
                state.selectedRoom = btn.getAttribute('data-room');
                const defaults = defaultBathMapping(state.selectedRoom);
                state.extraCounts.bath = defaults.bath > 1 ? defaults.bath - 1 : 0;
                state.extraCounts.wc = defaults.wc;
                const err = $('[data-room-error]');
                if (err) err.classList.add('hidden');
                renderRoomGrid();
                renderExtras();
            });
        });

        const zipInput = $('#calc-zip');
        if (zipInput) {
            zipInput.addEventListener('input', () => {
                zipInput.value = zipInput.value.replace(/\D/g, '').slice(0, 4);
                state.zipCode = zipInput.value;
                const err = $('[data-zip-error]');
                if (err) err.classList.add('hidden');
            });
        }

        const next1 = $('[data-action="next-1"]');
        if (next1) next1.addEventListener('click', () => { if (validateStep1()) goToStep(2); });
    }

    function wireStep2() {
        // Toggle (Estrich)
        $$('[data-extra-toggle]').forEach((card) => {
            const id = card.getAttribute('data-extra-toggle');
            card.addEventListener('click', () => {
                if (state.selectedAddOns.has(id)) state.selectedAddOns.delete(id);
                else state.selectedAddOns.add(id);
                renderExtras();
            });
        });

        // Countable extras
        $$('[data-extra-countable]').forEach((card) => {
            const key = card.getAttribute('data-extra-countable');

            // Swallow clicks inside the counter area so they don't bubble to the card
            // (matches the React source: onClick={(e) => e.stopPropagation()} on the counter div)
            const counter = $('[data-extra-counter]', card);
            if (counter) {
                counter.addEventListener('click', (e) => {
                    const countBtn = e.target.closest('[data-count]');
                    if (countBtn) {
                        state.extraCounts[key] = parseInt(countBtn.getAttribute('data-count'), 10);
                        renderExtras();
                    }
                    e.stopPropagation();
                });
            }

            // Outer card toggles 0 <-> 1
            card.addEventListener('click', () => {
                const current = state.extraCounts[key] || 0;
                state.extraCounts[key] = current > 0 ? 0 : 1;
                renderExtras();
            });
        });

        const back2 = $('[data-action="back-2"]');
        if (back2) back2.addEventListener('click', () => goToStep(1));
        const next2 = $('[data-action="next-2"]');
        if (next2) next2.addEventListener('click', () => goToStep(3));
    }

    function wireStep3() {
        const cleaning = $('#calc-cleaning-date');
        const today = new Date().toISOString().split('T')[0];
        if (cleaning) {
            cleaning.min = today;
            cleaning.addEventListener('change', () => {
                state.cleaningDate = cleaning.value;
                // Reset handover if earlier
                if (state.handoverDate && state.handoverDate < state.cleaningDate) {
                    state.handoverDate = '';
                    const h = $('#calc-handover-date');
                    if (h) h.value = '';
                }
                const hEl = $('#calc-handover-date');
                if (hEl) hEl.min = state.cleaningDate;
                const err = $('[data-cleaning-date-error]');
                if (err) err.classList.add('hidden');
            });
        }
        const handover = $('#calc-handover-date');
        if (handover) {
            handover.min = today;
            handover.addEventListener('change', () => {
                state.handoverDate = handover.value;
                const err = $('[data-handover-date-error]');
                if (err) err.classList.add('hidden');
            });
        }
        const handoverTime = $('#calc-handover-time');
        if (handoverTime) {
            handoverTime.addEventListener('change', () => { state.handoverTime = handoverTime.value; });
        }
        const notFixed = $('#calc-handover-not-fixed');
        if (notFixed) {
            notFixed.addEventListener('change', () => {
                state.handoverNotFixed = notFixed.checked;
                if (state.handoverNotFixed) {
                    state.handoverDate = '';
                    state.handoverTime = '';
                    if (handover) handover.value = '';
                    if (handoverTime) handoverTime.value = '';
                }
            });
        }

        const back3 = $('[data-action="back-3"]');
        if (back3) back3.addEventListener('click', () => goToStep(2));
        const next3 = $('[data-action="next-3"]');
        if (next3) next3.addEventListener('click', () => { if (validateStep3()) goToStep(4); });
    }

    function wireStep4() {
        // Payment method picker
        $$('[data-payment]').forEach((btn) => {
            btn.addEventListener('click', () => {
                state.paymentMethod = btn.getAttribute('data-payment');
                $$('[data-payment]').forEach((b) => {
                    const sel = b.getAttribute('data-payment') === state.paymentMethod;
                    b.classList.toggle('border-booking-orange', sel);
                    b.classList.toggle('bg-booking-orange/10', sel);
                    b.classList.toggle('border-border', !sel);
                    b.classList.toggle('bg-card', !sel);
                });
                const err = $('[data-payment-error]');
                if (err) err.classList.add('hidden');
            });
        });

        // Same-as-customer toggle
        const sameChk = $('#bk-same-address');
        const objBlock = $('[data-object-address]');
        if (sameChk) {
            sameChk.addEventListener('change', () => {
                state.sameAsCustomer = sameChk.checked;
                if (objBlock) objBlock.classList.toggle('hidden', state.sameAsCustomer);
                // Toggle required attribute on object fields
                ['bk-ostreet', 'bk-oplz', 'bk-ocity'].forEach((id) => {
                    const el = document.getElementById(id);
                    if (el) el.required = !state.sameAsCustomer;
                });
            });
        }

        const back4 = $('[data-action="back-4"]');
        if (back4) back4.addEventListener('click', () => goToStep(3));

        const form = $('#calc-booking-form');
        if (form) form.addEventListener('submit', handleBookingSubmit);
    }

    function wireProgressClicks() {
        $$('[data-progress-step], [data-progress-label]').forEach((btn) => {
            btn.addEventListener('click', () => {
                const s = parseInt(btn.getAttribute('data-progress-step') || btn.getAttribute('data-progress-label'), 10);
                if (s < state.step && state.step <= 4) goToStep(s);
            });
        });
    }

    // ===== Submission =====
    function populateHiddenInputs() {
        const setHidden = (name, value) => {
            const el = $(`[data-hidden="${name}"]`);
            if (el) el.value = value;
        };
        setHidden('PropertyType', state.propertyType);
        setHidden('RoomSize', state.selectedRoom);
        setHidden('ZipCode', state.zipCode);
        setHidden('Basement', state.selectedAddOns.has('basement') ? 'true' : 'false');
        Object.keys(state.extraCounts).forEach((key) => {
            setHidden(COUNTABLE_FIELD[key], String(state.extraCounts[key] || 0));
        });
        setHidden('CleaningDate', state.cleaningDate || '');
        setHidden('HandoverDate', state.handoverNotFixed ? '' : (state.handoverDate || ''));
        setHidden('HandoverTime', state.handoverNotFixed ? '' : (state.handoverTime || ''));
        setHidden('HandoverDateNotFixed', state.handoverNotFixed ? 'true' : 'false');
        setHidden('QuotedTotal', String(computeTotal()));
        setHidden('PaymentMethod', state.paymentMethod);
        setHidden('SameAsCustomer', state.sameAsCustomer ? 'true' : 'false');
    }

    async function handleBookingSubmit(e) {
        e.preventDefault();
        const errEl = $('[data-submit-error]');
        if (errEl) errEl.classList.add('hidden');

        if (!state.paymentMethod) {
            const pe = $('[data-payment-error]');
            if (pe) pe.classList.remove('hidden');
            return;
        }

        const form = e.target;
        const submitBtn = form.querySelector('[data-action="submit"]');

        populateHiddenInputs();

        // Browser native validation first (HTML5 required/pattern)
        if (!form.checkValidity()) {
            form.reportValidity();
            return;
        }

        if (submitBtn) {
            submitBtn.disabled = true;
            submitBtn.textContent = 'Sending …';
        }

        try {
            const fd = new FormData(form);
            // Anti-forgery token — Razor inserts it as __RequestVerificationToken
            const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
            const headers = {};
            if (tokenInput) headers['RequestVerificationToken'] = tokenInput.value;

            const res = await fetch(form.action, { method: 'POST', body: fd, headers });
            const data = await res.json().catch(() => null);

            if (!res.ok || !data || !data.ok) {
                const msg = (data && data.error) ? data.error : 'Your booking could not be sent. Please try again or call us.';
                if (errEl) { errEl.textContent = msg; errEl.classList.remove('hidden'); }
                if (submitBtn) { submitBtn.disabled = false; submitBtn.textContent = 'Confirm booking ✓'; }
                return;
            }

            // Success
            const idEl = $('[data-success-id]');
            const dateEl = $('[data-success-date]');
            const totalEl = $('[data-success-total]');
            if (idEl) idEl.textContent = data.bookingId || '';
            if (dateEl) dateEl.textContent = data.cleaningDate ? formatDateDE(data.cleaningDate) : '';
            if (totalEl) totalEl.textContent = String(data.total || computeTotal());
            state.step = 5;
            renderAll();
        } catch (err) {
            if (errEl) {
                errEl.textContent = 'Network error. Please try again or call us.';
                errEl.classList.remove('hidden');
            }
            if (submitBtn) { submitBtn.disabled = false; submitBtn.textContent = 'Confirm booking ✓'; }
        }
    }

    // ===== Bootstrap =====
    function bootstrap() {
        // Pre-fill from URL (?zip=X&room=Y) set by the hero form
        const params = new URLSearchParams(window.location.search);
        const zipFromUrl = (params.get('zip') || '').replace(/\D/g, '').slice(0, 4);
        const roomFromUrl = params.get('room') || '';

        if (zipFromUrl) {
            state.zipCode = zipFromUrl;
            const zipInput = $('#calc-zip');
            if (zipInput) zipInput.value = zipFromUrl;
        }

        if (roomFromUrl && APARTMENT_PRICES[roomFromUrl]) {
            state.selectedRoom = roomFromUrl;
            const defaults = defaultBathMapping(roomFromUrl);
            state.extraCounts.bath = defaults.bath > 1 ? defaults.bath - 1 : 0;
            state.extraCounts.wc = defaults.wc;
        }

        wireStep1();
        wireStep2();
        wireStep3();
        wireStep4();
        wireProgressClicks();

        // Auto-advance to step 2 if both zip + room came in valid from URL
        const zipValid = state.zipCode.length === 4 &&
            (typeof window.isValidZurichPlz !== 'function' || window.isValidZurichPlz(state.zipCode));
        if (zipValid && state.selectedRoom) {
            state.step = 2;
        }

        renderAll();
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', bootstrap);
    } else {
        bootstrap();
    }
})();
