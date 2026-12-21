// 历史界面预览。只改变控件外观，不读取文件。
(() => {
  const get = id => document.getElementById(id);
  const text = (id, value) => { if (get(id)) get(id).textContent = value; };
  const mark = (element, on) => element?.setAttribute('aria-pressed', String(on));
  const root = document.documentElement;
  const on = (id, fn) => get(id)?.addEventListener('click', fn);
  function direction(mode) {
    const encode = mode === 'encode';
    root.dataset.direction = mode;
    if (get('empty')) get('empty').dataset.mode = mode;
    mark(get('decode'), !encode);
    mark(get('encode'), encode);
    document.querySelector('.mode')?.classList.toggle('alt', encode);
    text('directionTitle', encode ? '混淆模式' : '解混淆模式');
    text('directionFlow', encode ? '原图 → 混淆图' : '混淆图 → 原图');
    text('strengthLabel', encode ? '混淆强度' : '解混淆强度');
    if (get('autoLevel')) get('autoLevel').hidden = encode;
    const run = get('run');
    if (run?.querySelector('span')) run.innerHTML = icon(encode ? 'shuffle' : 'unfold') + '<span>' + (encode ? '生成混淆图' : '还原为原图') + '</span>';
  }
  on('theme', () => {
    const paint = () => {
      const dark = root.classList.toggle('dark');
      get('theme').innerHTML = icon(dark ? 'sun' : 'moon');
      get('theme').title = dark ? '切换浅色模式' : '切换深色模式';
    };
    if (document.startViewTransition && !matchMedia('(prefers-reduced-motion: reduce)').matches) document.startViewTransition(paint);
    else paint();
  });
  for (const id of ['decode','encode']) on(id, () => direction(id));
  for (const id of ['standard','social','p1']) on(id, () => {
    for (const other of ['standard','social','p1']) mark(get(other), id === other);
    for (const field of ['strengthBox','repeatBox','formatBox']) if (get(field)) get(field).hidden = id !== 'standard';
    for (const field of ['exclusiveBox','socialBox','p1Box']) if (get(field)) get(field).hidden = field !== id + 'Box' && !(field === 'exclusiveBox' && id === 'social');
    text('exclusiveHelp','分享时请保留上下识别条，使用最新版折光还原。');
  });
  for (const group of ['.levels','.formats']) {
    const buttons = document.querySelectorAll(group + ' button');
    for (const button of buttons) button.onclick = () => {
      buttons.forEach(other => mark(other, other === button));
      if (group === '.formats' && get('qualityBox')) get('qualityBox').hidden = button.id !== 'jpg';
    };
  }
  on('repeat', () => get('repeat').setAttribute('aria-checked', String(get('repeat').getAttribute('aria-checked') !== 'true')));
  on('reset', () => location.reload());
  for (const id of ['open','sample','run','help','logs','hint']) on(id, () => alert('这是界面预览。处理图片请访问 prismimg.cn 或下载正式客户端。'));
  for (const event of ['dragover','drop']) window.addEventListener(event,e=>e.preventDefault());
  direction('decode');
})();
