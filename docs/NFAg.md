# NFAg - Nota Fiscal Fatura de Água e Saneamento Eletrônica (modelo 75)

Pacote NuGet: `Cosmospro.Net.NFAg` (projetos `NFAg.Classes`, `NFAg.Utils`, `NFAg.Wsdl` e `NFAg.Servicos`).
Testes: `NFAg.Testes` (MSTest).

A biblioteca é "carteiro": escreve no XML os valores informados, sem calcular nem arredondar. Um valor com mais
casas decimais do que o tipo do leiaute permite gera `InvalidOperationException` (ver `FormatacaoDecimal`).

## Referências normativas

Documentos do Portal da NFAg (https://dfe-portal.svrs.rs.gov.br/NFAG).

| Documento | Uso na biblioteca |
|-----------|-------------------|
| MOC NFAg 1.00l (agosto/2026), Visão Geral | Chave de acesso (§2.1.3), padrão de comunicação e `nfagDadosMsg`/`nfagResultMsg` (§3.2.2), assinatura (§3.2.4), área de dados (§3.4.1), eventos (§3.6, cap. 5 e §6.1), SEFAZ virtual (§3.8), webservices (§4.2 a §4.4), DV da chave (§7.4), QR Code (§9.2 a §9.4), WS disponíveis (cap. 12) |
| MOC NFAg 1.00l, Anexo I (Leiaute e Regras de Validação) | Numeração `#n` dos campos citada nos comentários das classes; regras G (ex.: G14, cStat 203) |
| NT 2026.001 RTC v1.01 | Vinculação de pagamento (`pgtoVinc`) e eventos 110300/110301 |
| NT 2026.002 v1.00 | Grupos do IBS e da CBS (seção 2), `ISUFEmit` (seção 3), antecipação de pagamento (`tpPagAnt`, `gPagAntecipado`, seção 6) |
| NT 2026.004 v1.02 | Valores líquidos (`vItemLiq`, `vProdLiq`, seção 2), regra do `vTotDFe` (seção 4), IBS/CBS no `gProcRef` (seção 6), `indOrigemQtd` 8 (seção 7), faturamento agregado/agregador (`tpFat` 4 e 5, `gAgregadora`, seção 8) |

Schemas embutidos: pacote `PL_NFAg_NT2026.004 RTC_1.02`, em `NFAg.Utils/Schemas` (cópia em `NFAg.Testes/Schemas`).

## Autorizador e endereços

A SVRS é o único autorizador da NFAg (MOC Visão Geral §3.8 e cap. 12): todas as UFs usam os mesmos endereços.
`EnderecadorNFAg.ObterAutorizador` devolve sempre `AutorizadorNFAg.SVRS`.

| Serviço | Produção | Homologação |
|---------|----------|-------------|
| NFAgRecepcao | `https://nfag.svrs.rs.gov.br/WS/NFAgRecepcao/NFAgRecepcao.asmx` | `https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgRecepcao/NFAgRecepcao.asmx` |
| NFAgConsulta | `https://nfag.svrs.rs.gov.br/WS/NFAgConsulta/NFAgConsulta.asmx` | `https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgConsulta/NFAgConsulta.asmx` |
| NFAgStatusServico | `https://nfag.svrs.rs.gov.br/WS/NFAgStatusServico/NFAgStatusServico.asmx` | `https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgStatusServico/NFAgStatusServico.asmx` |
| NFAgRecepcaoEvento | `https://nfag.svrs.rs.gov.br/WS/NFAgRecepcaoEvento/NFAgRecepcaoEvento.asmx` | `https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgRecepcaoEvento/NFAgRecepcaoEvento.asmx` |
| QR Code | `https://dfe-portal.svrs.rs.gov.br/nfag/qrCode` | igual (o `tpAmb` do QR Code identifica o ambiente) |

Não há serviço de distribuição (DistDFe) da NFAg. Para outros endereços (ex.: servidor simulado), informe
`ConfiguracaoServicoNFAg.Urls`.

## Webservices (SOAP 1.2)

| Serviço | Operação | Corpo |
|---------|----------|-------|
| NFAgRecepcao | `nfagRecepcao` | NFAg assinada, GZip + Base64 (texto em `nfagDadosMsg`) |
| NFAgConsulta | `nfagConsultaNF` | `consSitNFAg` (XML, sem compactação) |
| NFAgStatusServico | `nfagStatusServicoNF` | `consStatServNFAg` (XML, sem compactação) |
| NFAgRecepcaoEvento | `nfagRecepcaoEvento` | `eventoNFAg` assinado (XML, sem compactação) |

Namespace: `http://www.portalfiscal.inf.br/nfag/wsdl/{Servico}`; soapAction: `{namespace}/{operacao}`. Os WSDLs
oficiais de homologação da SVRS estão em `NFAg.Wsdl/Wsdl`. O SOAP Header não é informado. A resposta vem em
`nfagResultMsg`; `NFAgServicoWsdlBase.ExtrairRetorno` também aceita a grafia `NFAgResultMsg` e o invólucro
`{operação}Result` do WSDL.

## Uso

```csharp
var configuracao = new ConfiguracaoServicoNFAg
{
    cUF = Estado.RS,
    tpAmb = TipoAmbiente.Homologacao,
    Certificado = certificado,   // X509Certificate2 com chave privada
    TimeOut = 30000              // milissegundos
};

using var servicos = new ServicosNFAg(configuracao);

// Gera a chave (Id "NFAG" + 44 posições), o QR Code, assina, valida no XSD e envia (recepção síncrona).
var retorno = await servicos.AutorizarAsync(nfag);
if (retorno.Autorizada)          // cStat 100 ou 150
    Gravar(retorno.ProcXml);     // nfagProc

var situacao = await servicos.ConsultarSituacaoAsync(chave);
var status = await servicos.ConsultarStatusServicoAsync();
var cancelamento = await servicos.CancelarAsync(chave, cnpj, nProt, "Justificativa com 15 caracteres ou mais");
var vinculo = await servicos.VincularPagamentoAsync(chave, cnpj, nProt, new PagamentoRTC { /* ... */ });
var cancVinculo = await servicos.CancelarVinculacaoPagamentoAsync(chave, cnpj, nProt, nProtVincPgto);
```

`ValidarSchemas` (padrão `true`) valida todo XML enviado contra o XSD (inclusive o `detEvento` pelo schema do tipo de
evento); erros geram `ValidacaoSchemaNFAgException`. Uma resposta que a biblioteca não consegue ler gera
`RetornoNaoProcessadoNFAgException`, com o XML enviado e a resposta bruta.

## Chave de acesso e QR Code

- Chave (MOC VG §2.1.3): `cUF(2) + AAMM(4) + CNPJ(14) + mod(2) = 75 + serie(3) + nNF(9) + tpEmis(1) + nSiteAutoriz(1) + cNF(7) + cDV(1)`,
  gerada por `ExtNFAg.GerarChave` com `ChaveFiscal.ObterChaveComSiteAutorizador`. O DV é o módulo 11 (§7.4); o CNPJ pode
  ser alfanumérico.
- `infNFAg/@Id` = `"NFAG"` + chave. O XSD exige `NFAG` em maiúsculas (pattern `NFAG[0-9]{6}[A-Z0-9]{12}[0-9]{26}`),
  embora o MOC grafe "NFAg"; prevalece o XSD.
- QR Code (`infNFAgSupl/qrCodNFAg`, §9.2 e §9.4): emissão normal `URL?chNFAg={chave}&tpAmb={1|2}` (§9.2.1); em
  contingência off-line (`tpEmis = 2`) acrescenta `&sign=` com a assinatura RSA-SHA1, em Base64, dos 44 caracteres da
  chave, feita com o certificado que assina a NFAg (§9.2.2). Imagem com correção de erros nível M e UTF-8 (§9.3) fica
  a cargo do emissor.

## Eventos

| tpEvento | Evento | Autor | Classe do detalhe |
|----------|--------|-------|-------------------|
| 110111 | Cancelamento (nSeqEvento = 1, regra L02; MOC VG §6.1) | Emitente | `EvCancNFAg` |
| 110300 | Vinculação do pagamento (NT 2026.001, seção 3) | Emitente | `EvVincPgto` |
| 110301 | Cancelamento da vinculação do pagamento (NT 2026.001, seção 4) | Emitente | `EvCancVincPgto` |
| 240140, 240160, 240161, 240162, 240170 | Eventos de marcação do fisco (MOC VG §3.6) | Fisco | lidos em `DetEventoNFAg.EventoNaoMapeado` |

Id do evento (regra K04): `"ID" + tpEvento + chave + nSeqEvento` com 3 dígitos. `infEvento/infPAA` (CNPJ do provedor de
assinatura e autorização) é opcional no XSD; pelas regras K17/K18 do MOC VG §5, é exigido quando a NFAg é faturada por
terceiro (`tpFat = 2`) e vedado nos demais casos (exceto eventos do fisco). Os atalhos `CancelarAsync`,
`VincularPagamentoAsync` e `CancelarVinculacaoPagamentoAsync` aceitam o parâmetro opcional `cnpjPAA`, que preenche o grupo; sem
ele, o grupo não é enviado. O evento registrado (cStat 134, 135 ou 136) devolve o
`procEventoNFAg` montado por composição, com a assinatura original preservada.

## Particularidades do leiaute

- `det` tem um choice: a sequência `gTarif`, `prod`, `imposto`, `gProcRef`, `infAdProd` (faturamento normal, por
  terceiro, conjunto ou agregado) ou o grupo `gAgregadora` (faturamento agregador, `tpFat = 5`). Preencha só um ramo.
- `prod/gMedicao` tem o choice `gMedida` | `tpMotNaoLeitura`; `gFat` tem o choice `codDebAuto` | (`codBanco`, `codAgencia`).
- `imposto/IBSCBS` é obrigatório no XSD da NFAg (`TTribNFAg`: `CST`, `cClassTrib`, `indDoacao`, `gIBSCBS`, `gTribSN`,
  `gEstornoCred`). `ICMS` não existe na NFAg.
- Pelas regras da NT 2026.004 (seção 8), `gAgencia` é obrigatório para `tpFat` diferente de 5 e vedado para 5; `gFat` é
  obrigatório para `tpFat` 1, 3 e 5 e vedado para 2 e 4. O XSD deixa os dois opcionais: a biblioteca não impõe essas
  regras de negócio.
- `latGPS`/`longGPS` são texto (6 casas decimais, com sinal), copiados como informados.
- `vTotDFe`: a NT 2026.004 define `vNF + vIBS + vCBS`, exceto em 2026, quando é igual a `vNF`; na nota agregadora, é a
  soma de `gAgregadora/vTotDFe`. A biblioteca não calcula: grava o valor informado.

## Divergências entre XSD e MOC

| Ponto | XSD (vale para a validação) | MOC / Anexo I |
|-------|-----------------------------|---------------|
| Prefixo do Id | `NFAG` | "NFAg" |
| `ligacao` | `minOccurs="0"` | 1-1 (dispensada só para `tpFat = 5`) |
| `idLigacao` | `maxLength` 20, mas pattern `[!-ÿ]{1,15}` (na prática, 15) | 20 caracteres desde o MOC 1.00d |
| `gFat`, `gAgencia` | opcionais | obrigatórios conforme o `tpFat` (NT 2026.004, seção 8) |
| Documentação de `qEconomias` | copiada do campo `serie` | quantidade de economias |
| Documentação de `vItem` | cita energia elétrica (herdada da NF3e) | valor unitário do item |
| `gTribSN` | presente em `TTribNFAg` | sem leiaute próprio no Anexo I |
| `infEvento/infPAA` | documentação cita o faturamento conjunto | regras K17/K18: faturamento por terceiro (`tpFat = 2`) |

## Testes de integração

`NFAg.Testes/Integracao/HomologacaoSvrsTestes.cs` consulta o status da SVRS em homologação. Só roda com as variáveis
de ambiente `NFSE_HOMOLOG_CERT_PATH` (caminho do PFX) e `NFSE_HOMOLOG_CERT_SENHA`; sem elas fica inconclusivo.
