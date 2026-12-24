import { formatReply } from './format';

describe('formatReply', () => {
  it('turns bullets and bold into blocks', () => {
    expect(formatReply('You have **13** days.\n\n- one\n* two')).toEqual([
      { list: false, lines: [[{ text: 'You have ', bold: false }, { text: '13', bold: true }, { text: ' days.', bold: false }]] },
      { list: true, lines: [[{ text: 'one', bold: false }], [{ text: 'two', bold: false }]] },
    ]);
  });

  it('keeps HTML and unmatched stars as plain text', () => {
    expect(formatReply('<img src=x> 2 ** 3')).toEqual([
      { list: false, lines: [[{ text: '<img src=x> 2 ** 3', bold: false }]] },
    ]);
  });
});
