import { Component, signal } from '@angular/core';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { KeepFocus } from './keep-focus';

@Component({
  imports: [KeepFocus],
  template: `
    <section appKeepFocus>
      <h2 tabindex="-1" data-focus-fallback>Überschrift</h2>
      @switch (button()) {
        @case ('old') {
          <button type="button" id="old" data-focus-key="a" [disabled]="disabled()">Alt</button>
        }
        @case ('new') {
          <button type="button" id="new" data-focus-key="a" [disabled]="disabled()">Neu</button>
        }
      }
      <section appKeepFocus>
        <h3 id="inner-heading" tabindex="-1" data-focus-fallback>Innen</h3>
        @if (inner()) {
          <button type="button" id="inner" data-focus-key="b">Innen</button>
        }
      </section>
    </section>
    <button type="button" id="other">Woanders</button>
  `,
})
class Host {
  readonly button = signal<'old' | 'new' | 'none'>('old');
  readonly disabled = signal(false);
  readonly inner = signal(true);
}

describe('KeepFocus', () => {
  let fixture: ComponentFixture<Host>;

  beforeEach(async () => {
    fixture = TestBed.createComponent(Host);
    // Nur Elemente im Dokument können den Fokus haben.
    document.body.appendChild(fixture.nativeElement as HTMLElement);
    await fixture.whenStable();
  });

  afterEach(() => (fixture.nativeElement as HTMLElement).remove());

  function byId(id: string): HTMLElement {
    return (fixture.nativeElement as HTMLElement).querySelector<HTMLElement>(`#${id}`)!;
  }

  function clickOld(): void {
    byId('old').focus();
    byId('old').click();
  }

  it('render_ButtonReplaced_FocusesNewButton', async () => {
    clickOld();

    fixture.componentInstance.button.set('new');
    await fixture.whenStable();

    expect(document.activeElement).toBe(byId('new'));
  });

  it('render_ButtonDisabled_WaitsUntilEnabled', async () => {
    clickOld();

    fixture.componentInstance.disabled.set(true);
    fixture.componentInstance.button.set('new');
    await fixture.whenStable();
    expect(document.activeElement).toBe(document.body);

    fixture.componentInstance.disabled.set(false);
    await fixture.whenStable();
    expect(document.activeElement).toBe(byId('new'));
  });

  it('render_ButtonGone_FocusesFallback', async () => {
    clickOld();

    fixture.componentInstance.button.set('none');
    await fixture.whenStable();

    expect(document.activeElement?.textContent).toBe('Überschrift');
  });

  it('render_NestedButtonGone_FocusesFallbackOfInnerSection', async () => {
    byId('inner').focus();
    byId('inner').click();

    fixture.componentInstance.inner.set(false);
    await fixture.whenStable();

    expect(document.activeElement).toBe(byId('inner-heading'));
  });

  it('render_UserMovedFocus_DoesNotStealFocus', async () => {
    clickOld();
    byId('other').focus();
    byId('other').blur();

    fixture.componentInstance.button.set('new');
    await fixture.whenStable();

    expect(document.activeElement).toBe(document.body);
  });

  it('render_UserPressedElsewhere_DoesNotStealFocus', async () => {
    clickOld();
    byId('old').blur();
    // Ein Klick auf eine freie Stelle löst kein `focusin` aus.
    byId('other').dispatchEvent(new Event('pointerdown', { bubbles: true }));

    fixture.componentInstance.button.set('new');
    await fixture.whenStable();

    expect(document.activeElement).toBe(document.body);
  });

  it('render_DialogWasFocused_FocusesNewButton', async () => {
    clickOld();
    const dialog = document.createElement('ngb-modal-window');
    const confirm = document.createElement('button');
    dialog.appendChild(confirm);
    document.body.appendChild(dialog);
    confirm.focus();
    dialog.remove();

    fixture.componentInstance.button.set('new');
    await fixture.whenStable();

    expect(document.activeElement).toBe(byId('new'));
  });
});
