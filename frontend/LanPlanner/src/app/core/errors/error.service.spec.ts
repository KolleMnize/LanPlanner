import { TestBed } from '@angular/core/testing';
import { CONCURRENTLY_MODIFIED_TEXT, ErrorService, FALLBACK_ERROR_TEXT } from './error.service';

describe('ErrorService', () => {
  let service: ErrorService;

  beforeEach(() => {
    service = TestBed.inject(ErrorService);
  });

  it('show_ConcurrentlyModifiedCode_ShowsFixedText', () => {
    service.show({ status: 409, code: 'LanParty.ConcurrentlyModified', message: 'egal' });

    expect(service.messages().map((m) => m.text)).toEqual([CONCURRENTLY_MODIFIED_TEXT]);
  });

  it('show_OtherCode_ShowsMessage', () => {
    service.show({ status: 500, code: 'Game.Unexpected', message: 'Datenbank weg.' });

    expect(service.messages().map((m) => m.text)).toEqual(['Datenbank weg.']);
  });

  it('show_NoMessage_ShowsFallbackText', () => {
    service.show({ status: 0, code: null, message: null });

    expect(service.messages().map((m) => m.text)).toEqual([FALLBACK_ERROR_TEXT]);
  });

  it('dismiss_ExistingId_RemovesOnlyThatMessage', () => {
    service.show({ status: 500, code: null, message: 'eins' });
    service.show({ status: 500, code: null, message: 'zwei' });
    const first = service.messages()[0];

    service.dismiss(first.id);

    expect(service.messages().map((m) => m.text)).toEqual(['zwei']);
  });
});
