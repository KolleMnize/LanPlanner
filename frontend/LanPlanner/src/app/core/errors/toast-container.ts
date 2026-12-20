import { Component, inject } from '@angular/core';
import { NgbToast } from '@ng-bootstrap/ng-bootstrap';
import { ErrorService } from './error.service';

/** Zeigt die Meldungen des `ErrorService` als Toasts unten rechts. Sie verschwinden nach 8 s. */
@Component({
  selector: 'app-toast-container',
  imports: [NgbToast],
  host: {
    class: 'toast-container position-fixed bottom-0 end-0 p-3',
    'aria-live': 'polite',
    'aria-atomic': 'true',
  },
  template: `
    @for (message of errors.messages(); track message.id) {
      <ngb-toast
        class="text-bg-danger"
        [autohide]="true"
        [delay]="8000"
        (hidden)="errors.dismiss(message.id)"
      >
        <div class="d-flex">
          <div class="flex-grow-1">{{ message.text }}</div>
          <button
            type="button"
            class="btn-close btn-close-white ms-2"
            aria-label="Meldung schließen"
            (click)="errors.dismiss(message.id)"
          ></button>
        </div>
      </ngb-toast>
    }
  `,
})
export class ToastContainer {
  protected readonly errors = inject(ErrorService);
}
