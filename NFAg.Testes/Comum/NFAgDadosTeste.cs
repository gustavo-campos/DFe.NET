/********************************************************************************/
/* Projeto: Biblioteca ZeusNFe                                                  */
/* Biblioteca C# para emissão de Nota Fiscal Eletrônica - NFe e Nota Fiscal de  */
/* Consumidor Eletrônica - NFC-e (http://www.nfe.fazenda.gov.br)                */
/*                                                                              */
/* Direitos Autorais Reservados (c) 2014 Adenilton Batista da Silva             */
/*                                       Zeusdev Tecnologia LTDA ME             */
/*                                                                              */
/*  Você pode obter a última versão desse arquivo no GitHub                     */
/* localizado em https://github.com/adeniltonbs/Zeus.Net.NFe.NFCe               */
/*                                                                              */
/*                                                                              */
/*  Esta biblioteca é software livre; você pode redistribuí-la e/ou modificá-la */
/* sob os termos da Licença Pública Geral Menor do GNU conforme publicada pela  */
/* Free Software Foundation; tanto a versão 2.1 da Licença, ou (a seu critério) */
/* qualquer versão posterior.                                                   */
/*                                                                              */
/*  Esta biblioteca é distribuída na expectativa de que seja útil, porém, SEM   */
/* NENHUMA GARANTIA; nem mesmo a garantia implícita de COMERCIABILIDADE OU      */
/* ADEQUAÇÃO A UMA FINALIDADE ESPECÍFICA. Consulte a Licença Pública Geral Menor*/
/* do GNU para mais detalhes. (Arquivo LICENÇA.TXT ou LICENSE.TXT)              */
/*                                                                              */
/*  Você deve ter recebido uma cópia da Licença Pública Geral Menor do GNU junto*/
/* com esta biblioteca; se não, escreva para a Free Software Foundation, Inc.,  */
/* no endereço 59 Temple Street, Suite 330, Boston, MA 02111-1307 USA.          */
/* Você também pode obter uma copia da licença em:                              */
/* http://www.opensource.org/licenses/lgpl-license.php                          */
/*                                                                              */
/* Zeusdev Tecnologia LTDA ME - adenilton@zeusautomacao.com.br                  */
/* http://www.zeusautomacao.com.br/                                             */
/* Rua Comendador Francisco josé da Cunha, 111 - Itabaiana - SE - 49500-000     */
/********************************************************************************/
using System;
using System.Collections.Generic;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using NFAg.Classes.Flags;
using NFAg.Classes.Informacoes;
using NFAg.Classes.Tributacao;
using NFAg.Utils.Enderecos;
using NFAg.Utils.Extensoes;
using NFAgDocumento = NFAg.Classes.NFAg;

namespace NFAg.Testes.Comum;

/// <summary>
/// Monta NFAgs de teste válidas contra o XSD do pacote PL_NFAg_NT2026.004 RTC_1.02:
/// <list type="bullet">
/// <item><description><see cref="Minima"/>: somente os elementos obrigatórios do XSD.</description></item>
/// <item><description><see cref="Base"/>: faturamento normal com os grupos exigidos pelas regras de validação
/// (ligacao, gFat e gAgencia; NT 2026.004 v1.02, seção 8).</description></item>
/// <item><description><see cref="Completa"/>: todos os grupos do leiaute, inclusive IBS/CBS completo, gAgencia,
/// gQualiAgua, ligacao, gFat e gPIX.</description></item>
/// <item><description><see cref="Agregadora"/>: faturamento agregador (tpFat = 5), ramo gAgregadora do det.</description></item>
/// </list>
/// </summary>
/// <remarks>
/// Os documentos não têm Id, cDV, QR Code nem assinatura: esses campos são preenchidos pelas extensões
/// (<see cref="ExtNFAg"/>) ou por <c>ServicosNFAg.Preparar</c>. Os valores são fixos: a biblioteca não calcula
/// tributos nem totais.
/// </remarks>
internal static class NFAgDadosTeste
{
    /// <summary>Chave (modelo 75) usada nas referências a documentos anteriores (gSub, gFatConjunto, chNFAgAnt etc.).</summary>
    public const string ChaveReferenciada = "43261212345678000190750010000000011000000017";

    /// <summary>CNPJ do emitente de teste.</summary>
    public const string CnpjEmitente = "12345678000190";

    /// <summary>Data de emissão das NFAgs de teste.</summary>
    public static readonly DateTimeOffset DataEmissao = new DateTimeOffset(2026, 12, 15, 10, 30, 0, TimeSpan.FromHours(-3));

    /// <summary>NFAg só com os elementos obrigatórios do XSD (faturamento por terceiro, sem gFat nem gAgencia).</summary>
    /// <returns>A NFAg sem Id, QR Code e assinatura.</returns>
    public static NFAgDocumento Minima()
    {
        return new NFAgDocumento
        {
            infNFAg = new InfNFAg
            {
                versao = "1.00",
                ide = new IdeNFAg
                {
                    cUF = Estado.RS, tpAmb = TipoAmbiente.Homologacao, mod = ModeloDocumento.NFAg, serie = 1, nNF = 1,
                    cNF = "1000000", dhEmi = DataEmissao, tpEmis = TipoEmissaoNFAg.Normal, nSiteAutoriz = 0,
                    cMunFG = "4314902", finNFAg = FinalidadeNFAg.Normal, tpFat = TipoFaturamentoNFAg.PorTerceiro, verProc = "Teste 1.0"
                },
                emit = new EmitNFAg
                {
                    CNPJ = CnpjEmitente, xNome = "COMPANHIA DE SANEAMENTO TESTE",
                    enderEmit = Endereco("RUA A", "100", "90000000")
                },
                dest = new DestNFAg
                {
                    xNome = "CLIENTE TESTE", CPF = "12345678909",
                    enderDest = Endereco("RUA B", "1", "90000001")
                },
                det = new List<DetNFAg>
                {
                    new DetNFAg
                    {
                        nItem = "1",
                        prod = new ProdNFAg
                        {
                            indOrigemQtd = OrigemQuantidadeNFAg.Medido, cProd = "AGUA", xProd = "FORNECIMENTO DE AGUA", cClass = "0100101",
                            uMed = UnidadeMedidaItemNFAg.m3, qFaturada = 10m, vItem = 5.5m, vProd = 55m
                        },
                        imposto = new ImpostoNFAg { IBSCBS = new TribNFAg { CST = "410", cClassTrib = "410999" } }
                    }
                },
                total = new TotalNFAg
                {
                    vProd = 55m, vRetTribTot = new VRetTribTotNFAg(), vNF = 55m,
                    IBSCBSTot = TotalIbsCbs(0m, 0m, 0m, 0m),
                    vTotDFe = 55m
                }
            }
        };
    }

    /// <summary>
    /// NFAg de faturamento normal (tpFat = 1) de um emitente do RS, em homologação, com os grupos exigidos pelas regras de
    /// validação: ligacao, gFat e gAgencia.
    /// </summary>
    /// <returns>A NFAg sem Id, QR Code e assinatura.</returns>
    public static NFAgDocumento Base()
    {
        var d = Minima();
        var inf = d.infNFAg;
        inf.ide.tpFat = TipoFaturamentoNFAg.Normal;
        inf.emit.IE = "0123456789";
        inf.ligacao = new LigacaoNFAg { idLigacao = "LIG0001", tpLigacao = TipoLigacaoNFAg.AguaEsgoto, latGPS = "-30.034647", longGPS = "-51.217658" };

        var item = inf.det[0];
        item.imposto = new ImpostoNFAg
        {
            IBSCBS = new TribNFAg
            {
                CST = "000", cClassTrib = "000001",
                gIBSCBS = new CIBS
                {
                    vBC = 55m,
                    gIBSUF = new GIBSUF { pIBSUF = 0.1m, vIBSUF = 0.06m },
                    gIBSMun = new GIBSMun { pIBSMun = 0m, vIBSMun = 0m },
                    vIBS = 0.06m,
                    gCBS = new GCBS { pCBS = 0.9m, vCBS = 0.5m }
                }
            },
            PIS = new PISNFAg { CST = SituacaoTributariaPISCOFINSNFAg.TributavelAliquotaBasica, vBC = 55m, pPIS = 0.65m, vPIS = 0.36m },
            COFINS = new COFINSNFAg { CST = SituacaoTributariaPISCOFINSNFAg.TributavelAliquotaBasica, vBC = 55m, pCOFINS = 3m, vCOFINS = 1.65m }
        };

        inf.total.vPIS = 0.36m;
        inf.total.vCOFINS = 1.65m;
        inf.total.IBSCBSTot = TotalIbsCbs(55m, 0.06m, 0m, 0.5m);
        inf.gFat = new GFatNFAg
        {
            CompetFat = "202612", dVencFat = new DateTime(2027, 1, 10), dProxLeitura = new DateTime(2027, 1, 15),
            codBarras = "12345678901234567890", codDebAuto = "123"
        };
        inf.gAgencia = new GAgenciaNFAg
        {
            nAgenciaAtend = "AGENCIA CENTRO", enderAgenciaAtend = "RUA DA AGENCIA, 10 - CENTRO - PORTO ALEGRE",
            gHistCons = new List<GHistConsNFAg>
            {
                new GHistConsNFAg
                {
                    xHistorico = "Consumo Meses Anteriores",
                    gCons = new List<GConsNFAg> { new GConsNFAg { CompetFat = "202611", uMed = UnidadeMedidaNFAg.m3, qtdDias = "00030", volFat = 10m } },
                    medMensal = 10m
                }
            }
        };
        return d;
    }

    /// <summary>
    /// NFAg com todos os grupos do leiaute: contingência off-line, compra governamental, pagamento antecipado, substituição,
    /// faturamento conjunto, medidores, tarifas, medição, IBS/CBS completo (diferimento, devolução, redução, ALC/ZFM, tributação
    /// regular, compra governamental, Simples Nacional e estorno de crédito), PIS, COFINS, retenções, TFS, TFU, gProcRef,
    /// pgtoVinc, gFat (com gPIX), gAgencia, gQualiAgua, autXML, infAdic, infPAA e gRespTec.
    /// </summary>
    /// <returns>A NFAg sem Id, QR Code e assinatura.</returns>
    public static NFAgDocumento Completa()
    {
        var d = Base();
        var inf = d.infNFAg;
        inf.ide.tpEmis = TipoEmissaoNFAg.ContingenciaOffLine;
        inf.ide.finNFAg = FinalidadeNFAg.Substituicao;
        inf.ide.tpFat = TipoFaturamentoNFAg.Conjunto;
        inf.ide.dhCont = new DateTimeOffset(2026, 12, 15, 9, 0, 0, TimeSpan.FromHours(-3));
        inf.ide.xJust = "JUSTIFICATIVA DE CONTINGENCIA";
        inf.ide.gCompraGov = new CompraGovReduzido { tpEnteGov = TipoEnteGovernamental.Municipios, pRedutor = 10.5m, tpOperGov = TipoOperacaoGovernamental.FornecimentoPagamentoRealizado, refDFeAnt = new List<string> { ChaveReferenciada } };
        inf.ide.tpPagAnt = TipoPagamentoAntecipadoNFAg.FornecimentoPagamentoRealizadoAnteriormente;
        inf.emit.xFant = "FANTASIA";
        inf.emit.ISUFEmit = "12345678";
        inf.emit.enderEmit.xCpl = "SALA 1";
        inf.emit.enderEmit.fone = "5133334444";
        inf.emit.enderEmit.email = "a@b.com.br";
        inf.dest.IE = "ISENTO";
        inf.dest.IM = "12345";
        inf.dest.cNIS = "123456789012345";
        inf.dest.xNomeAdicional = "CONJUGE";
        inf.ligacao.idCodCliente = "CLI0001";
        inf.ligacao.codRoteiroLeitura = "ROTEIRO 1";
        inf.gSub = new GSubNFAg { chNFAg = ChaveReferenciada, motSub = MotivoSubstituicaoNFAg.ErroLeitura };
        inf.gMed = new List<GMedNFAg>
        {
            new GMedNFAg { nMed = "01", idMedidor = "HID001", dMedAnt = new DateTime(2026, 11, 15), dMedAtu = new DateTime(2026, 12, 15) },
            new GMedNFAg { nMed = "02", idMedidor = "000000", dMedAnt = new DateTime(2026, 11, 15), dMedAtu = new DateTime(2026, 12, 15) }
        };
        inf.gFatConjunto = new GFatConjuntoNFAg { chNFAgFat = ChaveReferenciada };

        var item = inf.det[0];
        item.gTarif = new List<GTarifNFAg>
        {
            new GTarifNFAg { dIniTarif = new DateTime(2026, 11, 15), dFimTarif = new DateTime(2026, 12, 15), nAto = "0123", anoAto = "2026", tpFaixaCons = FaixaConsumoNFAg.Medio }
        };
        item.prod.gMedicao = new GMedicaoNFAg
        {
            nMed = "01",
            gMedida = new GMedidaNFAg
            {
                tpGrMed = TipoGrandezaMedidaNFAg.AguaTratada, nUnidConsumo = "000000000000001", vUnidConsumo = 2.5m, uMed = UnidadeMedidaItemNFAg.m3,
                vMedAnt = 1000m, vMedAtu = 1010m, vConst = 1m, vMed = 10m
            }
        };
        item.prod.tpCategoria = CategoriaLigacaoNFAg.Residencial;
        item.prod.xCategoria = "RESIDENCIAL PADRAO";
        item.prod.qEconomias = "2";
        item.prod.fatorPoluicao = 1.5m;
        item.prod.vItemLiq = 5.1234m;
        item.prod.vProdLiq = 51.234m;
        item.prod.indDevolucao = IndicadorSimNFAg.Sim;
        item.prod.gPagAntecipado = new GPagAntecipadoNFAg { chDFePagAnt = ChaveReferenciada, nItemPagAnt = "1" };
        item.imposto.IBSCBS = new TribNFAg
        {
            CST = "000", cClassTrib = "000001", indDoacao = IndicadorSimNFAg.Sim,
            gIBSCBS = new CIBS
            {
                vBC = 55m,
                gIBSUF = new GIBSUF { pIBSUF = 0.1m, gDif = new Dif { pDif = 1m, vDif = 0.01m }, gDevTrib = new DevTrib { pDevTrib = 1m, vDevTrib = 0.01m }, gRed = new Red { pRedAliq = 10m, pAliqEfet = 0.09m }, vIBSUF = 0.05m },
                gIBSMun = new GIBSMun { pIBSMun = 0m, gDif = new Dif { pDif = 0m, vDif = 0m }, gDevTrib = new DevTrib { vDevTrib = 0m }, gRed = new Red { pRedAliq = 0m, pAliqEfet = 0m }, vIBSMun = 0m },
                vIBS = 0.05m,
                gCBS = new GCBS { pCBS = 0.9m, gDif = new Dif { pDif = 1m, vDif = 0.01m }, gDevTrib = new DevTrib { pDevTrib = 1m, vDevTrib = 0.01m }, gRed = new Red { pRedAliq = 10m, pAliqEfet = 0.81m }, gALCZFMCBS = new ALCZFMCBS { pAliqEfetRegCBS = 0.9m, vTribRegCBS = 0.5m }, vCBS = 0.45m },
                gTribRegular = new TribRegular { CSTReg = "000", cClassTribReg = "000001", pAliqEfetRegIBSUF = 0.1m, vTribRegIBSUF = 0.06m, pAliqEfetRegIBSMun = 0m, vTribRegIBSMun = 0m, pAliqEfetRegCBS = 0.9m, vTribRegCBS = 0.5m },
                gTribCompraGov = new TribCompraGov { pAliqIBSUF = 0.1m, vTribIBSUF = 0.06m, pAliqIBSMun = 0m, vTribIBSMun = 0m, pAliqCBS = 0.9m, vTribCBS = 0.5m }
            },
            gTribSN = new TribSN { gIBSSN = new GIBSSN { pIBSSN = 0.1m, vIBSSN = 0.06m }, gCBSSN = new GCBSSN { pCBSSN = 0.9m, vCBSSN = 0.5m } },
            gEstornoCred = new EstornoCred { vIBSEstCred = 0.01m, vCBSEstCred = 0.02m }
        };
        item.imposto.retTrib = new RetTribNFAg { vRetPIS = 0.36m, vRetCofins = 1.65m, vRetCSLL = 0.55m, vIRRF = 0.83m };
        item.imposto.TFS = new TFSNFAg { vBCTFS = 55m, pTFS = 1m, vTFS = 0.55m };
        item.imposto.TFU = new TFUNFAg { vBCTFU = 55m, pTFU = 0.5m, vTFU = 0.28m };
        item.gProcRef = new GProcRefNFAg
        {
            vItem = 5.5m, qFaturada = 10m, vProd = 55m, indDevolucao = IndicadorSimNFAg.Sim,
            gIBSCBS = new GIBSCBSProcRef { vBC = 55m, vIBSUF = 0.06m, vIBSMun = 0m, vCBS = 0.5m },
            gProc = new List<GProcNFAg> { new GProcNFAg { tpProc = TipoProcessoNFAg.JusticaFederal, nProcesso = "123" } }
        };
        item.infAdProd = "INFO ADICIONAL";

        inf.det.Add(new DetNFAg
        {
            nItem = "2", chNFAgAnt = ChaveReferenciada, nItemAnt = "1",
            prod = new ProdNFAg
            {
                indOrigemQtd = OrigemQuantidadeNFAg.Media, cProd = "ESGOTO", xProd = "COLETA DE ESGOTO", cClass = "0200101",
                gMedicao = new GMedicaoNFAg { nMed = "02", tpMotNaoLeitura = MotivoNaoLeituraNFAg.Consumidor },
                uMed = UnidadeMedidaItemNFAg.m3, qFaturada = 10m, vItem = 4m, vProd = 40m
            },
            imposto = new ImpostoNFAg { IBSCBS = new TribNFAg { CST = "410", cClassTrib = "410999" } }
        });

        inf.total.vProd = 95m;
        inf.total.vProdLiq = 91.23m;
        inf.total.vRetTribTot = new VRetTribTotNFAg { vRetPIS = 0.36m, vRetCofins = 1.65m, vRetCSLL = 0.55m, vIRRF = 0.83m };
        inf.total.vTFS = 0.55m;
        inf.total.vTFU = 0.28m;
        inf.total.vNF = 95m;
        inf.total.IBSCBSTot = TotalIbsCbs(55m, 0.05m, 0m, 0.45m);
        inf.total.IBSCBSTot.gIBS.gIBSUF.vDif = 0.01m;
        inf.total.IBSCBSTot.gIBS.gIBSUF.vDevTrib = 0.01m;
        inf.total.IBSCBSTot.gCBS.vDif = 0.01m;
        inf.total.IBSCBSTot.gCBS.vDevTrib = 0.01m;
        inf.total.IBSCBSTot.gTribSN = new GTribSNTot { vIBSSN = 0.06m, vCBSSN = 0.5m };
        inf.total.IBSCBSTot.gEstornoCred = new GEstornoCredTot { vIBSEstCred = 0.01m, vCBSEstCred = 0.02m };
        inf.total.vTotDFe = 95m;
        inf.pgtoVinc = new PgtoVincNFAg { pgto = new List<PagamentoRTC> { new PagamentoRTC { nPag = "1", idTransacao = "TX1", tpMeioPgto = "17", CNPJReceb = CnpjEmitente, CNPJBasePSP = "12345678" } } };
        inf.gFat.dApresFat = new DateTime(2026, 12, 16);
        inf.gFat.nFat = "123456";
        inf.gFat.codDebAuto = null;
        inf.gFat.codBanco = "001";
        inf.gFat.codAgencia = "1234";
        inf.gFat.enderCorresp = Endereco("RUA C", "3", "90000002");
        inf.gFat.gPIX = new GPIXNFAg { urlQRCodePIX = "00020101021226" };
        inf.gAgencia.econ = "10%";
        inf.gAgencia.econAcumulada = "15%";
        inf.gAgencia.sPrestador = "SELO1";
        inf.gAgencia.dEmissSelo = new DateTime(2026, 12, 1);
        inf.gAgencia.sRegulador = "SELO2";
        inf.gAgencia.gHistCons[0].gCons[0].medDiaria = 0.3333m;
        inf.gAgencia.gHistCons[0].gCons[0].consumo = 10m;
        inf.gQualiAgua = new GQualiAguaNFAg
        {
            CompetAnalise = "202611",
            gAnalise = new List<GAnaliseNFAg>
            {
                new GAnaliseNFAg
                {
                    xItemAnalisado = "CLORO RESIDUAL", nAmostraMinima = "0010", nAmostraAnalisada = "0012", nAmostraFPadrao = "0000",
                    nAmostraDPadrao = "0012", nMediaMensal = "1,2 mg/L", xValorReferencia = "0,2 a 5,0 mg/L"
                }
            },
            Conclusao = "AGUA DENTRO DO PADRAO", cProcesso = "PORTARIA GM/MS 888/2021", SistemaAbast = "SISTEMA CENTRO"
        };
        inf.autXML = new List<AutXMLNFAg> { new AutXMLNFAg { CNPJ = CnpjEmitente }, new AutXMLNFAg { CPF = "12345678909" } };
        inf.infAdic = new InfAdicNFAg { infAdFisco = "FISCO", infCpl = new List<string> { "CPL1", "CPL2" } };
        inf.infPAA = new InfPAANFAg { CNPJPAA = "98765432000198" };
        inf.gRespTec = new RespTecNFAg { CNPJ = CnpjEmitente, xContato = "CONTATO", email = "x@y.com.br", fone = "5133334444", idCSRT = "001", hashCSRT = "AAECAwQFBgcICQoLDA0ODxAREhM=" };
        return d;
    }

    /// <summary>
    /// NFAg de faturamento agregador (tpFat = 5): os itens usam o ramo gAgregadora e referenciam as notas agregadas em
    /// det/@chNFAgAnt (NT 2026.004 v1.02, seção 8). Sem ligacao e sem gAgencia, com gFat.
    /// </summary>
    /// <returns>A NFAg sem Id, QR Code e assinatura.</returns>
    public static NFAgDocumento Agregadora()
    {
        var d = Base();
        var inf = d.infNFAg;
        inf.ide.tpFat = TipoFaturamentoNFAg.Agregador;
        inf.ligacao = null;
        inf.gAgencia = null;
        inf.det = new List<DetNFAg>
        {
            new DetNFAg { nItem = "1", chNFAgAnt = ChaveReferenciada, gAgregadora = new GAgregadoraNFAg { cClass = "0900101", vTotDFe = 55m } }
        };
        inf.total = new TotalNFAg
        {
            vProd = 0m, vRetTribTot = new VRetTribTotNFAg(), vNF = 55m,
            IBSCBSTot = TotalIbsCbs(0m, 0m, 0m, 0m),
            vTotDFe = 55m
        };
        return d;
    }

    /// <summary>
    /// Gera a chave, o QR Code (da UF/ambiente da NFAg) e a assinatura, como faz o emissor antes do envio.
    /// </summary>
    /// <param name="nfag">NFAg a preparar.</param>
    /// <returns>A própria NFAg, pronta para serializar.</returns>
    public static NFAgDocumento Preparar(NFAgDocumento nfag)
    {
        var ide = nfag.infNFAg.ide;
        nfag.GerarChave();
        nfag.AdicionarQrCode(EnderecadorNFAg.ObterUrls(ide.cUF, ide.tpAmb).QrCode, CertificadoTeste.Certificado);
        nfag.Assinar(CertificadoTeste.Certificado);
        return nfag;
    }

    private static EnderecoNFAg Endereco(string logradouro, string numero, string cep)
    {
        return new EnderecoNFAg { xLgr = logradouro, nro = numero, xBairro = "CENTRO", cMun = "4314902", xMun = "PORTO ALEGRE", CEP = cep, UF = Estado.RS };
    }

    private static IBSCBSTot TotalIbsCbs(decimal vBC, decimal vIBSUF, decimal vIBSMun, decimal vCBS)
    {
        return new IBSCBSTot
        {
            vBCIBSCBS = vBC,
            gIBS = new GIBSTot { gIBSUF = new GIBSUFTot { vIBSUF = vIBSUF }, gIBSMun = new GIBSMunTot { vIBSMun = vIBSMun }, vIBS = vIBSUF + vIBSMun },
            gCBS = new GCBSTot { vCBS = vCBS }
        };
    }
}
