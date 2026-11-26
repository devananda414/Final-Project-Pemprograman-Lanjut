import docx

doc = docx.Document(r'C:\Users\RAZZ\Documents\FP PROGLAN\Proposal_Sistem_Informasi_Parkir_FINALANJING.docx')
p = doc.paragraphs[101]
print('p101 text:', repr(p.text))
print('p101 runs count:', len(p.runs))
for idx, r in enumerate(p.runs):
    blips = r._element.xpath('.//*[local-name()="blip"]')
    print(f'Run {idx}: text={repr(r.text)} | blips={len(blips)}')
