export interface Segment {
  text: string;
  bold: boolean;
}

export interface Block {
  list: boolean;
  lines: Segment[][];
}

/**
 * The only formatting a reply can have is bullets and **bold**. The result is data that the
 * template shows as text, so nothing the model writes can become HTML.
 */
export function formatReply(text: string): Block[] {
  const blocks: Block[] = [];
  let open: Block | undefined;

  for (const line of text.split('\n')) {
    if (!line.trim()) {
      open = undefined;
      continue;
    }
    const bullet = /^\s*[-*•]\s+(.*)$/.exec(line);
    const list = bullet !== null;
    if (!open || open.list !== list) {
      open = { list, lines: [] };
      blocks.push(open);
    }
    open.lines.push(segments(bullet ? bullet[1] : line));
  }
  return blocks;
}

/** Splitting on a captured group puts the bold parts at the odd positions. */
function segments(line: string): Segment[] {
  return line
    .split(/\*\*(.+?)\*\*/)
    .map((text, i) => ({ text, bold: i % 2 === 1 }))
    .filter((segment) => segment.text !== '');
}
