const paths = {
  image:"M5 4h14q2 0 2 2v12q0 2-2 2H5q-2 0-2-2V6q0-2 2-2ZM3 16l5-5 4 4 3-3 6 6M16 8.5a1.3 1.3 0 1 0 0 .1",
  sliders:"M3 7h4m5 0h9M3 17h10m5 0h3M7 7a2.5 2.5 0 1 1 0 .1M13 17a2.5 2.5 0 1 1 0 .1",
  shield:"M12 2.5c3 2 6 2.5 8 3v6q0 6-8 10-8-4-8-10v-6c2-.5 5-1 8-3Zm-3.5 9 2.5 2.6 5-5.1",
  moon:"M20.8 14.5A9 9 0 0 1 9.5 3.2a9 9 0 1 0 11.3 11.3Z",
  sun:"M17 12a5 5 0 1 1 0-.1M12 2v2m0 16v2M2 12h2m16 0h2M5 5l1.5 1.5m11 11L19 19M5 19l1.5-1.5m11-11L19 5",
  log:"M5 4q0-1 1-1h9l4 4v13q0 1-1 1H6q-1 0-1-1zM9 8h3m-3 4h6m-6 4h6",
  help:"M22 12a10 10 0 1 1 0-.01M9.2 9a2.85 2.85 0 1 1 4.4 2.45Q12 12.3 12 13.7m0 3.1v.12",
  info:"M22 12a10 10 0 1 1 0-.01M12 11v5m0-9v.2",
  folder:"M3 18V5a1 1 0 0 1 1-1h6l2 3h7q1 0 1 1v2M3 19l2-8q.2-1 1.5-1H21q1.2 0 1 1l-2 8q-.2 1-1.5 1H4q-1 0-1-1Z",
  undo:"M9 5 4 10l5 5M4 10h10q6 0 6 5.5V19",
  reset:"M3.6 10a8.5 8.5 0 1 1 1 6M3.5 4v6h6",
  trash:"M3 6h18m-12 0V3h6v3M5 6l1 13q0 2 2 2h8q2 0 2-2l1-13M10 10v7m4-7v7",
  compare:"M12 2v20M8 5H4q-1 0-1 1v12q0 1 1 1h4m8 0h4q1 0 1-1V6q0-1-1-1h-4",
  play:"M22 12a10 10 0 1 1 0-.01M10 8l6 4-6 4z",
  minus:"M5 12h14",plus:"M5 12h14m-7-7v14",
  fit:"M3 8V4h4m10 0h4v4M3 16v4h4m10 0h4v-4M7 9h10v6H7z",
  expand:"M4 10V4h6m4 16h6v-6M4 4l6 6m4 4 6 6",
  collapse:"M10 4v6H4m16 4h-6v6M4 4l6 6m4 4 6 6",
  unfold:"M4 4h6v6H4zM14 4h6v6h-6zM4 14h6v6H4zM14 14h6v6h-6z",
  shuffle:"M3 6h2c6 0 7 12 13 12h3m-3-3 3 3-3 3M3 18h2q2.5 0 4.8-3.5m4.2-6Q16 6 18 6h3m-3-3 3 3-3 3",
  download:"M12 3v12m-5-5 5 5 5-5M4 15v4q0 2 2 2h12q2 0 2-2v-4",
  close:"M6 6l12 12M6 18 18 6"
};
function icon(name) {
  return '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.8" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"><path d="'+paths[name]+'"/></svg>';
}
document.querySelectorAll('[data-icon]').forEach(i=>i.outerHTML=icon(i.dataset.icon));
