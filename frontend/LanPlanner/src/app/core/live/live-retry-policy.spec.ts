import { LiveRetryPolicy } from './live-retry-policy';

describe('LiveRetryPolicy', () => {
  const policy = new LiveRetryPolicy();
  const delayFor = (previousRetryCount: number) =>
    policy.nextRetryDelayInMilliseconds({ previousRetryCount });

  it('nextRetryDelay_FirstFourAttempts_Waits0And2And10And30Seconds', () => {
    expect([0, 1, 2, 3].map(delayFor)).toEqual([0, 2_000, 10_000, 30_000]);
  });

  it('nextRetryDelay_FifthAttempt_Waits30Seconds', () => {
    expect(delayFor(4)).toBe(30_000);
  });

  it('nextRetryDelay_ManyAttempts_NeverGivesUp', () => {
    expect(delayFor(1_000)).toBe(30_000);
  });
});
