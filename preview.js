// 历史界面预览。只改变控件外观，不读取文件。
(() => {
  const get = id => document.getElementById(id);
  const text = (id, value) => { if (get(id)) get(id).textContent = value; };
  const mark = (element, on) => element?.setAttribute('aria-pressed', String(on));
  const root = document.documentElement;
  const on = (id, fn) => get(id)?.addEventListener('click', fn);
  const hint = document.createElement('div');
  hint.id = 'stepHint';
  hint.className = 'idle';
  hint.setAttribute('role','status');
  document.querySelector('.actions').prepend(hint);
  for (const id of ['restore','clear','run','save']) get(id).hidden = true;
  get('clear').previousElementSibling.hidden = true;
  function direction(mode) {
    const encode = mode === 'encode';
    root.dataset.direction = mode;
    if (get('empty')) get('empty').dataset.mode = mode;
    mark(get('decode'), !encode);
    mark(get('encode'), encode);
    document.querySelector('.mode')?.classList.toggle('alt', encode);
    text('directionTitle', encode ? '等待导入原图' : '等待导入混淆图');
    text('directionFlow', '// IMAGE PREVIEW');
    text('strengthLabel', '处理强度');
    get('open').lastChild.nodeValue = encode ? '选择原图' : '选择混淆图';
    get('sample').lastChild.nodeValue = encode ? '试用示例原图' : '试用混淆示例';
    hint.textContent = encode ? '发送图片时，记得告诉对方使用的模式' : '请使用与混淆时相同的模式';
    text('exclusiveHelp', encode ? '分享时请保留上下识别条。\n请用最新版折光还原图片。' : '请打开带上下识别条的完整图片。\n压缩或缩放可能降低还原画质。');
    get('autoLevel').hidden = encode;
    document.querySelectorAll('.levels button').forEach(b => mark(b, encode ? b.textContent === '1.0' : b.id === 'autoLevel'));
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
    get('reset').hidden = id !== 'standard';
  });
  for (const group of ['.levels','.formats']) {
    const buttons = document.querySelectorAll(group + ' button');
    for (const button of buttons) button.onclick = () => {
      buttons.forEach(other => mark(other, other === button));
      if (group === '.formats' && get('qualityBox')) get('qualityBox').hidden = button.id !== 'jpg';
    };
  }
  on('repeat', () => get('repeat').setAttribute('aria-checked', String(get('repeat').getAttribute('aria-checked') !== 'true')));
  on('reset', () => {
    direction(root.dataset.direction);
    get('png').click();
    get('repeat').setAttribute('aria-checked','false');
    get('quality').value = 100;
    get('quality').dispatchEvent(new Event('input'));
  });
  get('quality').oninput = e => e.target.nextElementSibling.value = e.target.value + '%';
  for (const id of ['open','sample','run','help','logs','hint']) on(id, () => alert('这是界面预览。处理图片请访问 prismimg.cn 或下载正式客户端。'));
  for (const event of ['dragover','drop']) window.addEventListener(event,e=>e.preventDefault());
  direction('decode');
})();
