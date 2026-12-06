const fs = require('node:fs');
const CleanCSS = require('clean-css');

const result = new CleanCSS().minify(fs.readFileSync('Styles/app.css', 'utf8'));
for (const warning of result.warnings) {
  console.warn(warning);
}
if (result.errors.length > 0) {
  throw new Error(result.errors.join('\n'));
}
fs.writeFileSync('Styles/app.min.css', result.styles);
