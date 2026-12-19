import { Component, signal } from '@angular/core';
import { RouterLink, RouterOutlet } from '@angular/router';
import { NgbCollapse } from '@ng-bootstrap/ng-bootstrap';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, NgbCollapse],
  templateUrl: './app.html',
  styleUrl: './app.scss',
})
export class App {
  /** Ob das Menü auf schmalen Bildschirmen aufgeklappt ist. */
  protected readonly menuCollapsed = signal(true);

  protected toggleMenu(): void {
    this.menuCollapsed.update((collapsed) => !collapsed);
  }
}
