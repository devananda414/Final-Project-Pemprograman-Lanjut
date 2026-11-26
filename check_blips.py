import docx

doc = docx.Document(r'C:\Users\RAZZ\Documents\FP PROGLAN\Proposal_Sistem_Informasi_Parkir_FINALANJING.docx')
for i, p in enumerate(doc.paragraphs):
    blips = p._element.xpath('.//*[local-name()="blip"]')
    if blips or p.text.strip():
        print(f'{i}: text={repr(p.text[:40])} | blips={len(blips)}')
