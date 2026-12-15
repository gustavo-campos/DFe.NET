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
using NFCom.Classes.Flags;
using NFCom.Classes.Informacoes;
using NFCom.Classes.Tributacao;
using NFCom.Utils.Enderecos;
using NFCom.Utils.Extensoes;
using NFComDocumento = NFCom.Classes.NFCom;

namespace NFCom.Testes.Comum;

/// <summary>
/// Monta NFComs de teste válidas contra o XSD do pacote PL_NFCOM_1.00: uma mínima (<see cref="Base"/>) e uma
/// completa (<see cref="Completa"/>, com IBS/CBS, gSub, contingência e os grupos opcionais).
/// </summary>
/// <remarks>
/// Os documentos não têm Id, cDV, QR Code nem assinatura: esses campos são preenchidos pelas extensões
/// (<see cref="ExtNFCom"/>) ou por <c>ServicosNFCom.Preparar</c>.
/// </remarks>
internal static class NFComDadosTeste
{
    /// <summary>Chave usada nas referências a documentos anteriores (refDFeAnt, chNFComAnt etc.).</summary>
    public const string ChaveReferenciada = "43261212345678000190620010000000011000000010";

    /// <summary>CNPJ do emitente de teste.</summary>
    public const string CnpjEmitente = "12345678000190";

    /// <summary>Data de emissão das NFComs de teste.</summary>
    public static readonly DateTimeOffset DataEmissao = new DateTimeOffset(2026, 12, 15, 10, 30, 0, TimeSpan.FromHours(-3));

    /// <summary>NFCom mínima de um emitente do RS, em homologação, emissão normal.</summary>
    /// <returns>A NFCom sem Id, QR Code e assinatura.</returns>
    public static NFComDocumento Base()
    {
        return new NFComDocumento
        {
            infNFCom = new InfNFCom
            {
                versao = "1.00",
                ide = new IdeNFCom
                {
                    cUF = Estado.RS, tpAmb = TipoAmbiente.Homologacao, mod = ModeloDocumento.NFCom, serie = 1, nNF = 1,
                    cNF = "1000000", dhEmi = DataEmissao,
                    tpEmis = TipoEmissaoNFCom.Normal, nSiteAutoriz = 0, cMunFG = "4314902", finNFCom = FinalidadeNFCom.Normal,
                    tpFat = TipoFaturamentoNFCom.Normal, verProc = "Teste 1.0"
                },
                emit = new EmitNFCom
                {
                    CNPJ = CnpjEmitente, IE = "0123456789", CRT = RegimeTributarioNFCom.RegimeNormal, xNome = "EMPRESA TESTE",
                    enderEmit = new EnderecoEmitente { xLgr = "RUA A", nro = "100", xBairro = "CENTRO", cMun = "4314902", xMun = "PORTO ALEGRE", CEP = "90000000", UF = Estado.RS }
                },
                dest = new DestNFCom
                {
                    xNome = "CLIENTE TESTE", CPF = "12345678909", indIEDest = IndicadorIEDestinatarioNFCom.NaoContribuinte,
                    enderDest = new EnderecoDestinatario { xLgr = "RUA B", nro = "1", xBairro = "BAIRRO", cMun = "4314902", xMun = "PORTO ALEGRE", CEP = "90000001", UF = Estado.RS }
                },
                assinante = new AssinanteNFCom { iCodAssinante = "ASS001", tpAssinante = TipoAssinanteNFCom.ResidencialPessoaFisica, tpServUtil = TipoServicoUtilizadoNFCom.ProvimentoAcessoInternet, nContrato = "C123" },
                det = new List<DetNFCom>
                {
                    new DetNFCom
                    {
                        nItem = "1",
                        prod = new ProdNFCom { cProd = "P1", xProd = "INTERNET 100MB", cClass = "0100101", CFOP = "5307", uMed = UnidadeMedidaNFCom.UN, qFaturada = 1, vItem = 100m, vProd = 100m },
                        imposto = new ImpostoNFCom
                        {
                            ICMS00 = new ICMS00 { vBC = 100m, pICMS = 25m, vICMS = 25m },
                            PIS = new PIS { CST = SituacaoTributariaPISCOFINSNFCom.Cst01, vBC = 100m, pPIS = 0.65m, vPIS = 0.65m },
                            COFINS = new COFINS { CST = SituacaoTributariaPISCOFINSNFCom.Cst01, vBC = 100m, pCOFINS = 3m, vCOFINS = 3m }
                        }
                    }
                },
                total = new TotalNFCom
                {
                    vProd = 100m, ICMSTot = new ICMSTot { vBC = 100m, vICMS = 25m },
                    vCOFINS = 3m, vPIS = 0.65m, vRetTribTot = new VRetTribTot(), vNF = 100m
                },
                gFat = new GFat { CompetFat = "202612", dVencFat = new DateTime(2027, 1, 10), codBarras = "12345678901234567890" }
            }
        };
    }

    /// <summary>
    /// NFCom com os grupos opcionais preenchidos: contingência off-line, compra governamental, gSub, IBS/CBS
    /// (inclusive Simples Nacional), gProcRef, gRessarc, pgtoVinc, gFidelidade, autXML, infAdic e gRespTec.
    /// </summary>
    /// <returns>A NFCom sem Id, QR Code e assinatura.</returns>
    public static NFComDocumento Completa()
    {
        var d = Base();
        var inf = d.infNFCom;
        inf.ide.indPrePago = IndicadorSimNFCom.Sim;
        inf.ide.tpEmis = TipoEmissaoNFCom.Contingencia;
        inf.ide.dhCont = new DateTimeOffset(2026, 12, 15, 9, 0, 0, TimeSpan.FromHours(-3));
        inf.ide.xJust = "JUSTIFICATIVA DE CONTINGENCIA";
        inf.ide.gCompraGov = new CompraGovReduzido { tpEnteGov = TipoEnteGovernamental.Municipios, pRedutor = 10.5m, tpOperGov = TipoOperacaoGovernamental.FornecimentoPagamentoRealizado, refDFeAnt = new List<string> { ChaveReferenciada, ChaveReferenciada } };
        inf.ide.tpPagAnt = TipoPagamentoAntecipadoNFCom.FornecimentoPagamentoRealizadoAnteriormente;
        inf.emit.xFant = "FANTASIA";
        inf.emit.ISUFEmit = "12345678";
        inf.emit.tpRegimeIBSCBS = TipoRegimeApuracaoIBSCBS.SimplesNacionalComRegimeRegular;
        inf.emit.enderEmit.fone = "5133334444";
        inf.emit.enderEmit.email = "a@b.com.br";
        inf.dest.enderDest.UF = Estado.EX;
        inf.dest.enderDest.cPais = "1058";
        inf.dest.enderDest.xPais = "BRASIL";
        var a = inf.assinante;
        a.dContratoIni = new DateTime(2025, 1, 1);
        a.NroTermPrinc = "51999990000";
        a.cUFPrinc = Estado.RS;
        a.cMunPrinc = "4314902";
        a.TermAdic = new List<TerminalAdicional> { new TerminalAdicional { NroTermAdic = "51999990001", cUFAdic = Estado.RS }, new TerminalAdicional { NroTermAdic = "11999990002", cUFAdic = Estado.SP } };
        inf.gSub = new GSubNFCom { gNF = new GNFReferenciada { CNPJ = CnpjEmitente, mod = ModeloNotaFiscalPapelNFCom.Modelo22, serie = "001", nNF = 10, CompetEmis = "202501", hash115 = "q83vEjRWeJA=" }, motSub = MotivoSubstituicaoNFCom.RegimeEspecial };
        var det = inf.det[0];
        det.chNFComAnt = ChaveReferenciada;
        det.nItemAnt = "1";
        det.indNFComAntPapelFatCentral = IndicadorSimNFCom.Sim;
        det.prod.vDesc = 1m;
        det.prod.vItemLiq = 90.12345678m;
        det.prod.vProdLiq = 90.5m;
        det.prod.dExpiracao = new DateTime(2027, 1, 1);
        det.prod.indDevolucao = IndicadorSimNFCom.Sim;
        det.prod.CNPJCobrTerc = CnpjEmitente;
        det.prod.gPagAntecipado = new GPagAntecipado { chDFePagAnt = ChaveReferenciada, nItemPagAnt = "1" };
        det.imposto.ICMS00.pFCP = 2.1234m;
        det.imposto.ICMS00.vFCP = 2m;
        det.imposto.ICMSUFDest = new List<ICMSUFDest> { new ICMSUFDest { cUFDest = Estado.SP, vBCUFDest = 100m, pFCPUFDest = 2m, pICMSUFDest = 18m, cBenefUFDest = "SP123456" } };
        det.imposto.FUST = new FUST { vBC = 100m, pFUST = 1m, vFUST = 1m };
        det.imposto.FUNTTEL = new FUNTTEL { vBC = 100m, pFUNTTEL = 0.5m, vFUNTTEL = 0.5m };
        det.imposto.retTrib = new RetTrib { vRetPIS = 0.65m, vRetCofins = 3m, vRetCSLL = 1m, vBCIRRF = 100m, vIRRF = 1.5m };
        det.imposto.IBSCBS = new TribNFCom
        {
            CST = "000", cClassTrib = "000001", indDoacao = IndicadorSimNFCom.Sim,
            gIBSCBS = new CIBS
            {
                vBC = 100m,
                gIBSUF = new GIBSUF { pIBSUF = 0.1m, gDif = new Dif { pDif = 1m, vDif = 0.01m }, gDevTrib = new DevTrib { pDevTrib = 1m, vDevTrib = 0.01m }, gRed = new Red { pRedAliq = 10m, pAliqEfet = 0.09m }, vIBSUF = 0.1m },
                gIBSMun = new GIBSMun { pIBSMun = 0m, vIBSMun = 0m },
                vIBS = 0.1m,
                gCBS = new GCBS { pCBS = 0.9m, gALCZFMCBS = new ALCZFMCBS { pAliqEfetRegCBS = 0.9m, vTribRegCBS = 0.9m }, vCBS = 0.9m },
                gTribRegular = new TribRegular { CSTReg = "000", cClassTribReg = "000001" },
                gTribCompraGov = new TribCompraGov()
            },
            gTribSN = new TribSN { gIBSSN = new GIBSSN { pIBSSN = 1m, vIBSSN = 1m }, gCBSSN = new GCBSSN { pCBSSN = 1m, vCBSSN = 1m } },
            gEstornoCred = new EstornoCred()
        };
        det.gProcRef = new GProcRef { vItem = 100m, qFaturada = 1.5m, vProd = 150m, vFCP = 1m, gIBSCBS = new GIBSCBSProcRef(), gProc = new List<GProc> { new GProc { tpProc = TipoProcessoNFCom.JusticaFederal, nProcesso = "123" } } };
        det.gRessarc = new GRessarc { tpRessarc = TipoRessarcimentoNFCom.Outros, dRef = new DateTime(2026, 11, 1), xObs = "OBSERVACAO DO RESSARCIMENTO" };
        det.infAdProd = "INFO ADICIONAL";
        inf.det.Add(new DetNFCom { nItem = "2", prod = new ProdNFCom { cProd = "P2", xProd = "ITEM SEM ICMS", cClass = "0100201", uMed = UnidadeMedidaNFCom.Minuto, qFaturada = 10, vItem = 0.12345678m, vProd = 1.23m }, imposto = new ImpostoNFCom { indSemCST = IndicadorSimNFCom.Sim } });
        inf.det.Add(new DetNFCom { nItem = "3", prod = new ProdNFCom { cProd = "P3", xProd = "ITEM SN", cClass = "0100301", uMed = UnidadeMedidaNFCom.GB, qFaturada = 1, vItem = 1m, vProd = 1m }, imposto = new ImpostoNFCom { ICMSSN = new ICMSSN() } });
        inf.det.Add(new DetNFCom { nItem = "4", prod = new ProdNFCom { cProd = "P4", xProd = "ITEM ANTECIP", cClass = "0100401", uMed = UnidadeMedidaNFCom.MB, qFaturada = 1, vItem = 1m, vProd = 1m }, imposto = new ImpostoNFCom { gICMSPrevistoPagtoAntecip = new GICMSPrevistoPagtoAntecip { vICMSPrevisto = 0m } } });
        inf.det.Add(new DetNFCom { nItem = "5", prod = new ProdNFCom { cProd = "P5", xProd = "ITEM 90", cClass = "0100501", uMed = UnidadeMedidaNFCom.UN, qFaturada = 1, vItem = 1m, vProd = 1m }, imposto = new ImpostoNFCom { ICMS90 = new ICMS90 { vBC = 1m, pICMS = 1m, vICMS = 0.01m, vICMSDeson = 0m, cBenef = "RS123456", pFCP = 1m, vFCP = 0m } } });
        inf.det.Add(new DetNFCom { nItem = "6", prod = new ProdNFCom { cProd = "P6", xProd = "ITEM 20", cClass = "0100601", uMed = UnidadeMedidaNFCom.UN, qFaturada = 1, vItem = 1m, vProd = 1m }, imposto = new ImpostoNFCom { ICMS20 = new ICMS20 { pRedBC = 10m, vBC = 0.9m, pICMS = 1m, vICMS = 0.01m, vICMSDeson = 0m, cBenef = "RS12345678" } } });
        inf.det.Add(new DetNFCom { nItem = "7", prod = new ProdNFCom { cProd = "P7", xProd = "ITEM 40", cClass = "0100701", uMed = UnidadeMedidaNFCom.UN, qFaturada = 1, vItem = 1m, vProd = 1m }, imposto = new ImpostoNFCom { ICMS40 = new ICMS40 { CST = SituacaoTributariaICMSNFCom.Cst41 } } });
        inf.det.Add(new DetNFCom { nItem = "8", prod = new ProdNFCom { cProd = "P8", xProd = "ITEM 51", cClass = "0100801", uMed = UnidadeMedidaNFCom.UN, qFaturada = 1, vItem = 1m, vProd = 1m }, imposto = new ImpostoNFCom { ICMS51 = new ICMS51() } });
        inf.pgtoVinc = new PgtoVinc { pgto = new List<PagamentoRTC> { new PagamentoRTC { nPag = "1", idTransacao = "TX1", tpMeioPgto = "17", CNPJReceb = CnpjEmitente, CNPJBasePSP = "12345678" } } };
        inf.total.vProdLiq = 90.5m;
        inf.total.IBSCBSTot = new IBSCBSTot
        {
            vBCIBSCBS = 100m,
            gIBS = new GIBSTot { gIBSUF = new GIBSUFTot { vIBSUF = 0.1m }, gIBSMun = new GIBSMunTot(), vIBS = 0.1m },
            gCBS = new GCBSTot { vCBS = 0.9m },
            gTribSN = new GTribSNTot { vIBSSN = 1m, vCBSSN = 1m },
            gEstornoCred = new GEstornoCredTot()
        };
        inf.total.vTotDFe = 101m;
        inf.gFidelidade = new GFidelidade { qtdSaldoPts = "100", dRefSaldoPts = new DateTime(2026, 12, 1), qtdPtsResg = "0", dRefResgPts = new DateTime(2026, 12, 1) };
        inf.gFat.dPerUsoIni = new DateTime(2026, 11, 1);
        inf.gFat.dPerUsoFim = new DateTime(2026, 11, 30);
        inf.gFat.codDebAuto = "123";
        inf.gFat.codBanco = "001";
        inf.gFat.codAgencia = "1234";
        inf.gFat.enderCorresp = inf.emit.enderEmit;
        inf.gFat.gPIX = new GPIX { urlQRCodePIX = "00020101021226" };
        inf.autXML = new List<AutXML> { new AutXML { CNPJ = CnpjEmitente }, new AutXML { CPF = "12345678909" } };
        inf.infAdic = new InfAdic { infAdFisco = "FISCO", infCpl = new List<string> { "CPL1", "CPL2" } };
        inf.gRespTec = new RespTec { CNPJ = CnpjEmitente, xContato = "CONTATO", email = "x@y.com.br", fone = "5133334444", idCSRT = "001", hashCSRT = "AAECAwQFBgcICQoLDA0ODxAREhM=" };
        return d;
    }

    /// <summary>
    /// Gera a chave, o QR Code (da UF/ambiente da NFCom) e a assinatura, como faz o emissor antes do envio.
    /// </summary>
    /// <param name="nfcom">NFCom a preparar.</param>
    /// <returns>A própria NFCom, pronta para serializar.</returns>
    public static NFComDocumento Preparar(NFComDocumento nfcom)
    {
        var ide = nfcom.infNFCom.ide;
        nfcom.GerarChave();
        nfcom.AdicionarQrCode(EnderecadorNFCom.ObterUrls(ide.cUF, ide.tpAmb).QrCode, CertificadoTeste.Certificado);
        nfcom.Assinar(CertificadoTeste.Certificado);
        return nfcom;
    }
}
