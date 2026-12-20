import { Component, effect, inject, signal } from '@angular/core';
import { RouterLink, RouterLinkActive, RouterOutlet } from '@angular/router';
import { NgbCollapse, NgbModal, NgbModalRef } from '@ng-bootstrap/ng-bootstrap';
import { CurrentUserService } from './core/current-user/current-user.service';
import { NameDialog } from './core/current-user/name-dialog';
import { NoAccess } from './core/current-user/no-access';
import { ToastContainer } from './core/errors/toast-container';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, NgbCollapse, NoAccess, ToastContainer],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  private readonly currentUser = inject(CurrentUserService);
  private readonly modal = inject(NgbModal);
  private nameDialog: NgbModalRef | null = null;

  protected readonly state = this.currentUser.state;
  protected readonly user = this.currentUser.user;

  /** Ob das Menü auf schmalen Bildschirmen aufgeklappt ist. */
  protected readonly menuCollapsed = signal(true);

  constructor() {
    void this.currentUser.load();

    // Nicht registriert → Namensdialog, der sich nur durch erfolgreiche Registrierung schließt.
    effect(() => {
      if (this.state().kind === 'unregistered' && this.nameDialog === null) {
        this.nameDialog = this.modal.open(NameDialog, {
          backdrop: 'static',
          keyboard: false,
          ariaLabelledBy: 'name-dialog-title',
        });
        // Zu ist zu: Fällt der Zustand später wieder auf `unregistered`, öffnet sich ein neuer Dialog.
        const reset = () => (this.nameDialog = null);
        this.nameDialog.result.then(reset, reset);
      }
    });
  }

  protected toggleMenu(): void {
    this.menuCollapsed.update((collapsed) => !collapsed);
  }

  protected retry(): void {
    void this.currentUser.load();
  }
}
