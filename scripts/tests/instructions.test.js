const assert = require('node:assert/strict');
const fs = require('node:fs');
const path = require('node:path');

const root = path.resolve(__dirname, '../..');
const read = name => fs.readFileSync(path.join(root, name), 'utf8');
const agents = read('AGENTS.md');
assert.ok(agents.includes('work-acceptance.md#instruction-consistency'), 'Missing acceptance rule');
const sdk = JSON.parse(read('global.json')).sdk.version;
const targets = read('Directory.Build.targets');
const property = name => targets.match(new RegExp(`<${name}>([^<]+)</${name}>`))[1];
assert.ok(agents.includes(`SDK ${sdk} / C# ${property('LangVersion')}`), 'Refresh the repository baseline');
const testing = read('.agents/instructions/testing.instructions.md');
for (const value of [`Threshold=${property('Threshold')}`, property('ThresholdType'), property('ThresholdStat')]) {
    assert.ok(testing.includes('`' + value + '`'), 'Coverage guidance disagrees with ' + value);
}

const scope = text => text.match(/^applyTo:\s*['"]([^'"]+)['"]/m)?.[1];
const dir = '.agents/instructions';
// Pass the adopted vc.Agentic checkout for a coordinated review. Local CI needs no sibling checkout.
const library = process.argv[2] && path.resolve(process.argv[2], '.agents/skills');
if (library) assert.ok(fs.existsSync(library), 'Missing vc.Agentic skills directory');
const related = new Set();
const files = fs.readdirSync(path.join(root, dir)).filter(name => name.endsWith('.instructions.md'));
const adapters = fs.readdirSync(path.join(root, '.github/instructions')).filter(name => name.endsWith('.instructions.md'));
assert.deepEqual(files.sort(), adapters.sort(), 'Scoped guidance and adapters must pair');
for (const name of files) {
    const canonical = read(dir + '/' + name);
    const adapter = read('.github/instructions/' + name);
    assert.ok(scope(canonical) && scope(canonical) !== '**/*', 'Missing domain scope in ' + name);
    assert.equal(scope(adapter), scope(canonical), 'Scope mismatch in ' + name);
    assert.ok(adapter.includes(`(../../${dir}/${name})`), 'Incorrect adapter target in ' + name);
    for (const [, file] of canonical.matchAll(/^  - (\.agents\/instructions\/\S+)/gm)) {
        assert.ok(fs.existsSync(path.join(root, file)), name + ' references missing ' + file);
    }
    if (library) {
        const list = canonical.match(/^related_skills:[^\n]*\n((?:[ \t]+[^\n]*\n)*)/m);
        if (!list) continue;
        assert.ok(list[1].trim(), 'Missing skill list in ' + name);
        for (const entry of list[1].trimEnd().split(/\r?\n/)) {
            const skill = entry.match(/^  - ([\w-]+)\s*$/)?.[1];
            assert.ok(skill, 'Invalid skill reference in ' + name + ': ' + entry);
            assert.ok(fs.existsSync(path.join(library, skill, 'SKILL.md')), name + ' references missing ' + skill);
            related.add(skill);
        }
    }
}
if (library) {
    assert.ok(related.size > 0, 'Expected external skill references');
    console.log(`Resolved ${related.size} distinct vc.Agentic skills.`);
}
for (const file of ['AGENTS.md', 'CLAUDE.md', 'GEMINI.md', '.github/copilot-instructions.md',
    '.agents/copilot-instructions.md', dir + '/copilot-instructions.md',
    ...files.map(name => dir + '/' + name)]) {
    assert.doesNotMatch(read(file), /C# (?:8|12|13)\b|MSTest \d+\.\d+\.\d+|AzureAPI\/|line,branch,method|^\s*dotnet (?:test|build)\b/im, file);
}
console.log(`Checked ${files.length} scoped instruction pairs and the SDK, language and coverage guidance.`);
