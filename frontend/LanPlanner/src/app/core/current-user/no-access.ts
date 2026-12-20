import { Component } from '@angular/core';

/** Seite statt der App, wenn das Backend 401 liefert (keine Anmeldung über Cloudflare Access). */
@Component({
  selector: 'app-no-access',
  template: `
    <h1 class="h3">Kein Zugang</h1>
    <p>Dir fehlt die Anmeldung über Cloudflare Access, hier kannst du nichts tun.</p>
  `,
})
export class NoAccess {}
