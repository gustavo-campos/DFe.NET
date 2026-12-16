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
using System.IO;
using System.Threading.Tasks;
using System.Xml;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFCom.Classes.Flags;
using NFCom.Classes.Servicos.Evento;
using NFCom.Servicos;
using NFCom.Servicos.Configuracao;
using NFCom.Servicos.Retornos;
using NFCom.Servicos.Wsdl;
using NFCom.Testes.Comum;
using NFCom.Testes.Servicos.Dubles;
using NFCom.Utils.Enderecos;
using NFCom.Utils.Extensoes;
using NFCom.Utils.Validacao;
using NFComDocumento = NFCom.Classes.NFCom;

namespace NFCom.Testes.Servicos;

/// <summary>
/// Testes de <see cref="ServicosNFCom"/> com uma fábrica de clientes SOAP simulada (<see cref="FabricaWsdlFalsa"/>):
/// preparação, autorização síncrona, envio de XML assinado, consultas, cancelamento, certificado ausente e
/// desligamento da validação de schema.
/// </summary>
[TestClass]
public class ServicosNFComTestes
{
    private const string NamespaceNFCom = "http://www.portalfiscal.inf.br/nfcom";
    private const string ChaveMg = RetornosSefazTeste.ChaveRejeicaoMg;
    private static readonly DateTimeOffset DataEvento = new DateTimeOffset(2026, 12, 15, 11, 0, 0, TimeSpan.FromHours(-3));

    private static ConfiguracaoServicoNFCom Configuracao(Estado uf = Estado.RS)
    {
        return new ConfiguracaoServicoNFCom { cUF = uf, tpAmb = TipoAmbiente.Homologacao, Certificado = CertificadoTeste.Certificado };
    }

    private static NFComDocumento NFComDe(Estado uf, string cMun)
    {
        var nfcom = NFComDadosTeste.Base();
        nfcom.infNFCom.ide.cUF = uf;
        nfcom.infNFCom.ide.cMunFG = cMun;
        nfcom.infNFCom.emit.enderEmit.UF = uf;
        nfcom.infNFCom.emit.enderEmit.cMun = cMun;
        return nfcom;
    }

    private static string ChaveEnviada(XmlNode enviado)
    {
        var documento = enviado as XmlDocument ?? enviado.OwnerDocument!;
        var infNFCom = (XmlElement)documento.GetElementsByTagName("infNFCom", NamespaceNFCom)[0]!;
        return infNFCom.GetAttribute("Id").Substring(ExtNFCom.PrefixoId.Length);
    }

    private static string Texto(XmlNode enviado, string elemento)
    {
        var documento = enviado as XmlDocument ?? enviado.OwnerDocument!;
        return documento.GetElementsByTagName(elemento, NamespaceNFCom)[0]!.InnerText;
    }

    private static string OuterXml(XmlNode enviado)
    {
        return enviado is XmlDocument documento ? documento.DocumentElement!.OuterXml : enviado.OuterXml;
    }

    [TestMethod("Dada uma NFCom do RS, quando preparada, então devolve XML assinado, válido no XSD e com o QR Code da SVRS em homologação")]
    public void DadaNFComDoRsQuandoPreparadaEntaoXmlAssinadoValidoComQrCode()
    {
        // Arrange
        var nfcom = NFComDadosTeste.Base();
        nfcom.infNFCom.versao = null;
        using var servicos = new ServicosNFCom(Configuracao(), new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicos.Preparar(nfcom);

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        Assert.AreEqual("1.00", nfcom.infNFCom.versao, "Versão do leiaute preenchida pela configuração.");
        Assert.AreEqual("https://dfe-portal.svrs.rs.gov.br/nfcom/qrCode?chNFCom=" + nfcom.ObterChave() + "&tpAmb=2", nfcom.infNFComSupl.qrCodNFCom);
    }

    [TestMethod("Dada uma NFCom de MG, quando preparada, então o QR Code usa a URL de MG")]
    public void DadaNFComDeMgQuandoPreparadaEntaoQrCodeDeMg()
    {
        // Arrange
        var nfcom = NFComDe(Estado.MG, "3106200");
        using var servicos = new ServicosNFCom(Configuracao(Estado.RS), new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicos.Preparar(nfcom);

        // Assert
        StringAssert.Contains(xml, "<qrCodNFCom>https://portalnfcom.fazenda.mg.gov.br/qrcode?chNFCom=31");
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
    }

    [TestMethod("Dada uma NFCom sem ide, quando preparada, então lança ArgumentException")]
    public void DadaNFComSemIdeQuandoPreparadaEntaoLanca()
    {
        // Arrange
        using var servicos = new ServicosNFCom(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var nfcom = NFComDadosTeste.Base();
        nfcom.infNFCom.ide = null;

        // Act / Assert
        Assert.ThrowsException<ArgumentException>(() => servicos.Preparar(nfcom));
        Assert.ThrowsException<ArgumentException>(() => servicos.Preparar(null!));
    }

    [TestMethod("Dado um retNFCom com cStat 100, quando autorizada de forma assíncrona, então Autorizada é verdadeiro e o nfcomProc é válido no XSD")]
    public async Task DadoRetornoAutorizadoQuandoAutorizadaAsyncEntaoProcValido()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNFCom(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFCom(Configuracao(), fabrica);
        var nfcom = NFComDadosTeste.Base();

        // Act
        var retorno = await servicos.AutorizarAsync(nfcom);

        // Assert
        Assert.IsTrue(retorno.Autorizada);
        Assert.IsNotNull(retorno.ProcXml);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.ProcXml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(retorno.ProcXml));
        Assert.AreEqual(RetornosSefazTeste.NumeroProtocolo, retorno.Retorno.protNFCom.infProt.nProt);
        Assert.AreEqual(nfcom.ObterChave(), retorno.Retorno.protNFCom.infProt.chNFCom);
        Assert.AreEqual(1, fabrica.Chamadas.Count);
        Assert.AreEqual(ServicoNFCom.Recepcao, fabrica.Ultima.Servico);
        Assert.IsTrue(fabrica.Ultima.Assincrona);
        Assert.AreEqual(EnderecadorNFCom.ObterUrls(Estado.RS, TipoAmbiente.Homologacao).NFComRecepcao, fabrica.Ultima.Configuracao.Url);
        Assert.AreSame(CertificadoTeste.Certificado, fabrica.Ultima.Configuracao.CertificadoDigital);
        Assert.AreEqual(retorno.EnvioXml, OuterXml(fabrica.Ultima.Enviado));
    }

    [TestMethod("Dado um retNFCom com cStat 100, quando autorizada de forma síncrona, então usa Executar e monta o nfcomProc")]
    public void DadoRetornoAutorizadoQuandoAutorizadaSincronaEntaoProcValido()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNFCom(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFCom(Configuracao(), fabrica);

        // Act
        var retorno = servicos.Autorizar(NFComDadosTeste.Base());

        // Assert
        Assert.IsTrue(retorno.Autorizada);
        Assert.IsFalse(fabrica.Ultima.Assincrona);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.ProcXml));
    }

    [TestMethod("Dado um retNFCom com cStat 150, quando autorizada, então é considerada autorizada fora de prazo")]
    public async Task DadoRetornoAutorizadoForaDePrazoQuandoAutorizadaEntaoAutorizada()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNFCom(ChaveEnviada(enviado), 150, "Autorizado o uso da NFCom, autorização fora de prazo"));
        using var servicos = new ServicosNFCom(Configuracao(), fabrica);

        // Act
        var retorno = await servicos.AutorizarAsync(NFComDadosTeste.Base());

        // Assert
        Assert.IsTrue(retorno.Autorizada);
        Assert.IsNotNull(retorno.ProcXml);
    }

    [TestMethod("Dada a rejeição real 231 de MG, quando autorizada, então Autorizada é falso e não há nfcomProc")]
    public async Task DadaRejeicaoRealDeMgQuandoAutorizadaEntaoNaoAutorizada()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RejeicaoMg231);
        using var servicos = new ServicosNFCom(Configuracao(Estado.MG), fabrica);
        var nfcom = NFComDe(Estado.MG, "3169406");

        // Act
        var retorno = await servicos.AutorizarAsync(nfcom);

        // Assert
        Assert.IsFalse(retorno.Autorizada);
        Assert.IsNull(retorno.ProcXml);
        Assert.AreEqual(231, retorno.Retorno.cStat);
        Assert.AreEqual(231, retorno.Retorno.protNFCom.infProt.cStat);
        Assert.AreEqual("Rejeição: IE do emitente não vinculada ao CNPJ", retorno.Retorno.xMotivo);
        Assert.AreEqual(RetornosSefazTeste.RejeicaoMg231, retorno.RetornoXml);
        Assert.AreEqual("https://hnfcom.fazenda.mg.gov.br/nfcom/services/NFComRecepcao", fabrica.Ultima.Configuracao.Url);
    }

    [TestMethod("Dado um retNFCom de rejeição sem protNFCom, quando autorizada, então Autorizada é falso")]
    public async Task DadoRetornoSemProtocoloQuandoAutorizadaEntaoNaoAutorizada()
    {
        // Arrange
        const string retNFCom = "<retNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><tpAmb>2</tpAmb><cUF>43</cUF><verAplic>RS20240708154558</verAplic><cStat>215</cStat><xMotivo>Rejeição: Falha no schema XML</xMotivo></retNFCom>";
        using var servicos = new ServicosNFCom(Configuracao(), new FabricaWsdlFalsa(retNFCom));

        // Act
        var retorno = await servicos.AutorizarAsync(NFComDadosTeste.Base());

        // Assert
        Assert.IsFalse(retorno.Autorizada);
        Assert.IsNull(retorno.ProcXml);
        Assert.IsNull(retorno.Retorno.protNFCom);
    }

    [TestMethod("Dado um retNFCom com cStat 100 que a biblioteca não consegue ler, quando autorizada de forma assíncrona, então lança RetornoNaoProcessadoNFComException com o XML enviado e a resposta bruta")]
    public async Task DadoRetornoAutorizadoIlegivelQuandoAutorizadaAsyncEntaoLancaComRespostaBruta()
    {
        // Arrange
        string? respostaSefaz = null;
        var fabrica = new FabricaWsdlFalsa(enviado => respostaSefaz = RetornoAutorizadoIlegivel(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFCom(Configuracao(), fabrica);

        // Act
        var excecao = await Assert.ThrowsExceptionAsync<RetornoNaoProcessadoNFComException>(() => servicos.AutorizarAsync(NFComDadosTeste.Base()));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(OuterXml(fabrica.Ultima.Enviado), excecao.EnvioXml);
        Assert.IsNotNull(excecao.InnerException);
        StringAssert.Contains(excecao.Message, "RetornoXml");
    }

    [TestMethod("Dado um retNFCom com cStat 100 que a biblioteca não consegue ler, quando autorizada de forma síncrona, então lança RetornoNaoProcessadoNFComException com a resposta bruta")]
    public void DadoRetornoAutorizadoIlegivelQuandoAutorizadaSincronaEntaoLancaComRespostaBruta()
    {
        // Arrange
        string? respostaSefaz = null;
        var fabrica = new FabricaWsdlFalsa(enviado => respostaSefaz = RetornoAutorizadoIlegivel(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFCom(Configuracao(), fabrica);

        // Act
        var excecao = Assert.ThrowsException<RetornoNaoProcessadoNFComException>(() => servicos.Autorizar(NFComDadosTeste.Base()));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(OuterXml(fabrica.Ultima.Enviado), excecao.EnvioXml);
        Assert.IsNotNull(excecao.InnerException);
    }

    [TestMethod("Dado um XML assinado e um retNFCom ilegível, quando enviado, então lança RetornoNaoProcessadoNFComException com o XML informado e a resposta bruta")]
    public async Task DadoXmlAssinadoERetornoIlegivelQuandoEnviadoEntaoLancaComRespostaBruta()
    {
        // Arrange
        using var preparador = new ServicosNFCom(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var xmlAssinado = preparador.Preparar(NFComDadosTeste.Base());
        string? respostaSefaz = null;
        using var servicos = new ServicosNFCom(Configuracao(), new FabricaWsdlFalsa(enviado => respostaSefaz = RetornoAutorizadoIlegivel(ChaveEnviada(enviado))));

        // Act
        var excecao = await Assert.ThrowsExceptionAsync<RetornoNaoProcessadoNFComException>(() => servicos.EnviarXmlAssinadoAsync(xmlAssinado));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(xmlAssinado, excecao.EnvioXml);
    }

    [TestMethod("Dado um XML já assinado, quando enviado, então o XML enviado é exatamente o informado e a URL é da UF do documento")]
    public async Task DadoXmlAssinadoQuandoEnviadoEntaoEnviaExatamenteOInformado()
    {
        // Arrange
        using var preparador = new ServicosNFCom(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var xml = preparador.Preparar(NFComDe(Estado.MG, "3106200"));
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNFCom(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFCom(Configuracao(Estado.RS), fabrica);

        // Act
        var retorno = await servicos.EnviarXmlAssinadoAsync(xml);

        // Assert
        Assert.AreEqual(xml, OuterXml(fabrica.Ultima.Enviado));
        Assert.AreEqual(xml, retorno.EnvioXml);
        Assert.AreEqual("https://hnfcom.fazenda.mg.gov.br/nfcom/services/NFComRecepcao", fabrica.Ultima.Configuracao.Url);
        Assert.IsTrue(retorno.Autorizada);
        StringAssert.Contains(retorno.ProcXml, xml);
    }

    [TestMethod("Dado um XML assinado inválido no XSD, quando enviado, então lança ValidacaoSchemaNFComException sem chamar o webservice")]
    public async Task DadoXmlAssinadoInvalidoQuandoEnviadoEntaoLancaSemChamar()
    {
        // Arrange
        using var preparador = new ServicosNFCom(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var xml = preparador.Preparar(NFComDadosTeste.Base()).Replace("<verProc>Teste 1.0</verProc>", string.Empty);
        var fabrica = new FabricaWsdlFalsa("<x/>");
        using var servicos = new ServicosNFCom(Configuracao(), fabrica);

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ValidacaoSchemaNFComException>(() => servicos.EnviarXmlAssinadoAsync(xml));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dada uma chave de MG, quando consultada a situação, então envia consSitNFCom com a chave e o tpAmb à URL de MG")]
    public async Task DadaChaveDeMgQuandoConsultadaSituacaoEntaoEnviaConsultaAUrlDeMg()
    {
        // Arrange
        const string retorno = "<retConsSitNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>W-1.11.14</verAplic><cStat>217</cStat><xMotivo>Rejeição: NFCom não consta na base de dados da SEFAZ</xMotivo><cUF>31</cUF></retConsSitNFCom>";
        var fabrica = new FabricaWsdlFalsa(retorno);
        using var servicos = new ServicosNFCom(Configuracao(Estado.RS), fabrica);

        // Act
        var resultado = await servicos.ConsultarSituacaoAsync(ChaveMg);

        // Assert
        Assert.AreEqual(ServicoNFCom.Consulta, fabrica.Ultima.Servico);
        Assert.AreEqual("https://hnfcom.fazenda.mg.gov.br/nfcom/services/NFComConsulta", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual("consSitNFCom", (fabrica.Ultima.Enviado as XmlDocument)!.DocumentElement!.LocalName);
        Assert.AreEqual(ChaveMg, Texto(fabrica.Ultima.Enviado, "chNFCom"));
        Assert.AreEqual("2", Texto(fabrica.Ultima.Enviado, "tpAmb"));
        Assert.AreEqual("CONSULTAR", Texto(fabrica.Ultima.Enviado, "xServ"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(resultado.EnvioXml));
        Assert.AreEqual(217, resultado.Retorno.cStat);
        Assert.AreEqual(Estado.MG, resultado.Retorno.cUF);
    }

    [TestMethod("Dada uma chave inválida, quando consultada a situação, então lança ArgumentException sem chamar o webservice")]
    [DataRow(null)]
    [DataRow("3126120869854300013662001897338190102771197")]
    [DataRow("00261208698543000136620018973381901027711979")]
    [DataRow("AB261208698543000136620018973381901027711979")]
    public async Task DadaChaveInvalidaQuandoConsultadaSituacaoEntaoLanca(string? chave)
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa("<x/>");
        using var servicos = new ServicosNFCom(Configuracao(), fabrica);

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => servicos.ConsultarSituacaoAsync(chave!));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dado o retorno real de status de MG, quando consultado o status, então interpreta cStat, cUF, tMed e dhRetorno")]
    public async Task DadoRetornoRealDeMgQuandoConsultadoStatusEntaoInterpreta()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServicoMg);
        using var servicos = new ServicosNFCom(Configuracao(Estado.MG), fabrica);

        // Act
        var resultado = await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.AreEqual(ServicoNFCom.StatusServico, fabrica.Ultima.Servico);
        Assert.AreEqual("https://hnfcom.fazenda.mg.gov.br/nfcom/services/NFComStatusServico", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual("STATUS", Texto(fabrica.Ultima.Enviado, "xServ"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(resultado.EnvioXml));
        var ret = resultado.Retorno;
        Assert.AreEqual(107, ret.cStat);
        Assert.AreEqual("Serviço em Operação", ret.xMotivo);
        Assert.AreEqual(Estado.MG, ret.cUF);
        Assert.AreEqual(TipoAmbiente.Homologacao, ret.tpAmb);
        Assert.AreEqual("W-1.11.14", ret.verAplic);
        Assert.AreEqual(0, ret.tMed);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 9, 35, 12, TimeSpan.FromHours(-3)), ret.dhRecbto);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 9, 35, 12, TimeSpan.FromHours(-3)), ret.dhRetorno);
        Assert.AreEqual(RetornosSefazTeste.StatusServicoMg, resultado.RetornoXml);
    }

    [TestMethod("Dado o retorno real de status da SVRS, quando consultado o status, então interpreta sem dhRetorno e preserva o xMotivo")]
    public async Task DadoRetornoRealDaSvrsQuandoConsultadoStatusEntaoInterpreta()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServicoSvrs);
        using var servicos = new ServicosNFCom(Configuracao(Estado.RS), fabrica);

        // Act
        var resultado = await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.AreEqual("https://nfcom-homologacao.svrs.rs.gov.br/WS/NFComStatusServico/NFComStatusServico.asmx", fabrica.Ultima.Configuracao.Url);
        var ret = resultado.Retorno;
        Assert.AreEqual(107, ret.cStat);
        Assert.AreEqual("Serviço em Operação ", ret.xMotivo);
        Assert.AreEqual(Estado.RS, ret.cUF);
        Assert.AreEqual(1, ret.tMed);
        Assert.IsNull(ret.dhRetorno);
        Assert.IsNull(ret.xObs);
    }

    [TestMethod("Dada uma chave de MG e um retorno 135, quando cancelada, então envia eventoNFCom 110111 assinado e devolve o procEventoNFCom válido")]
    public async Task DadaChaveDeMgERetorno135QuandoCanceladaEntaoEnviaEventoEDevolveProc()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(_ => RetornosSefazTeste.RetEventoNFCom(ChaveMg, 135, "110111", "31"));
        using var servicos = new ServicosNFCom(Configuracao(Estado.RS), fabrica);

        // Act
        var retorno = await servicos.CancelarAsync(ChaveMg, "08698543000136", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento);

        // Assert
        var enviado = fabrica.Ultima.Enviado;
        Assert.AreEqual(ServicoNFCom.RecepcaoEvento, fabrica.Ultima.Servico);
        Assert.AreEqual("https://hnfcom.fazenda.mg.gov.br/nfcom/services/NFComRecepcaoEvento", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual("eventoNFCom", (enviado as XmlDocument)!.DocumentElement!.LocalName);
        Assert.AreEqual("110111", Texto(enviado, "tpEvento"));
        Assert.AreEqual("31", Texto(enviado, "cOrgao"));
        Assert.AreEqual("1", Texto(enviado, "nSeqEvento"));
        Assert.AreEqual("08698543000136", Texto(enviado, "CNPJ"));
        Assert.AreEqual("2026-12-15T11:00:00-03:00", Texto(enviado, "dhEvento"));
        Assert.AreEqual("ID110111" + ChaveMg + "001", ((XmlElement)(enviado as XmlDocument)!.GetElementsByTagName("infEvento", NamespaceNFCom)[0]!).GetAttribute("Id"));
        Assert.AreEqual(RetornosSefazTeste.NumeroProtocolo, Texto(enviado, "nProt"));
        Assert.AreEqual(EventoDadosTeste.JustificativaValida, Texto(enviado, "xJust"));
        Assert.AreEqual("Cancelamento", Texto(enviado, "descEvento"));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(retorno.EnvioXml));
        Assert.IsTrue(retorno.Registrado);
        Assert.IsNotNull(retorno.ProcXml);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.ProcXml));
        Assert.AreEqual(TipoEventoNFCom.Cancelamento, retorno.Retorno.infEvento.TipoEvento);
    }

    [TestMethod("Dado um retorno de rejeição do evento, quando cancelada, então Registrado é falso e não há procEventoNFCom")]
    public async Task DadoRetornoDeRejeicaoQuandoCanceladaEntaoSemProc()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNFCom(EventoDadosTeste.Chave, 501));
        using var servicos = new ServicosNFCom(Configuracao(), fabrica);

        // Act
        var retorno = await servicos.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento);

        // Assert
        Assert.IsFalse(retorno.Registrado);
        Assert.IsNull(retorno.ProcXml);
        Assert.AreEqual(501, retorno.Retorno.infEvento.cStat);
        Assert.AreEqual("43", Texto(fabrica.Ultima.Enviado, "cOrgao"));
    }

    [TestMethod("Dado um retEventoNFCom 135 que a biblioteca não consegue ler, quando cancelada, então lança RetornoNaoProcessadoNFComException com o evento enviado e a resposta bruta")]
    public async Task DadoRetornoDeEventoIlegivelQuandoCanceladaEntaoLancaComRespostaBruta()
    {
        // Arrange
        var respostaSefaz = RetornosSefazTeste.RetEventoNFCom(EventoDadosTeste.Chave).Replace("<infEvento><tpAmb>2</tpAmb>", "<infEvento><tpAmb>9</tpAmb>");
        var fabrica = new FabricaWsdlFalsa(respostaSefaz);
        using var servicos = new ServicosNFCom(Configuracao(), fabrica);

        // Act
        var excecao = await Assert.ThrowsExceptionAsync<RetornoNaoProcessadoNFComException>(() => servicos.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(OuterXml(fabrica.Ultima.Enviado), excecao.EnvioXml);
        Assert.IsNotNull(excecao.InnerException);
    }

    [TestMethod("Dada uma chave inválida, quando cancelada, então lança ArgumentException")]
    public async Task DadaChaveInvalidaQuandoCanceladaEntaoLanca()
    {
        // Arrange
        using var servicos = new ServicosNFCom(Configuracao(), new FabricaWsdlFalsa("<x/>"));

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => servicos.CancelarAsync("123", "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida));
    }

    [TestMethod("Dada uma configuração sem certificado, quando chamados os serviços, então lança InvalidOperationException sem chamar o webservice")]
    public async Task DadaConfiguracaoSemCertificadoQuandoChamadosEntaoLanca()
    {
        // Arrange
        var configuracao = Configuracao();
        configuracao.Certificado = null;
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServicoSvrs);
        using var servicos = new ServicosNFCom(configuracao, fabrica);

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => servicos.Preparar(NFComDadosTeste.Base()));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.AutorizarAsync(NFComDadosTeste.Base()));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.ConsultarStatusServicoAsync());
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.ConsultarSituacaoAsync(ChaveMg));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.CancelarAsync(ChaveMg, "08698543000136", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dada uma NFCom fora do XSD, quando preparada com ValidarSchemas desligado, então não valida; ligado, lança")]
    public void DadaNFComForaDoXsdQuandoPreparadaSemValidacaoEntaoNaoValida()
    {
        // Arrange
        var semValidacao = Configuracao();
        semValidacao.ValidarSchemas = false;
        var nfcomSemValidacao = NFComDadosTeste.Base();
        nfcomSemValidacao.infNFCom.ide.verProc = null;
        var nfcomComValidacao = NFComDadosTeste.Base();
        nfcomComValidacao.infNFCom.ide.verProc = null;
        using var servicosSemValidacao = new ServicosNFCom(semValidacao, new FabricaWsdlFalsa("<x/>"));
        using var servicosComValidacao = new ServicosNFCom(Configuracao(), new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicosSemValidacao.Preparar(nfcomSemValidacao);

        // Assert
        Assert.IsFalse(xml.Contains("<verProc>"));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        var excecao = Assert.ThrowsException<ValidacaoSchemaNFComException>(() => servicosComValidacao.Preparar(nfcomComValidacao));
        StringAssert.Contains(excecao.Message, "verProc");
    }

    [TestMethod("Dado um cancelamento com xJust curto, quando cancelado com ValidarSchemas desligado, então envia; ligado, lança pelo schema do evento")]
    public async Task DadoCancelamentoComXJustCurtoQuandoCanceladoEntaoValidacaoDecide()
    {
        // Arrange
        var semValidacao = Configuracao();
        semValidacao.ValidarSchemas = false;
        var fabricaSem = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNFCom(EventoDadosTeste.Chave, 501));
        var fabricaCom = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNFCom(EventoDadosTeste.Chave, 501));
        using var servicosSem = new ServicosNFCom(semValidacao, fabricaSem);
        using var servicosCom = new ServicosNFCom(Configuracao(), fabricaCom);

        // Act
        await servicosSem.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, "curta", DataEvento);

        // Assert
        Assert.AreEqual(1, fabricaSem.Chamadas.Count);
        var excecao = await Assert.ThrowsExceptionAsync<ValidacaoSchemaNFComException>(() =>
            servicosCom.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, "curta", DataEvento));
        StringAssert.Contains(excecao.Message, "detEvento/evCancNFCom");
        Assert.AreEqual(0, fabricaCom.Chamadas.Count);
    }

    [TestMethod("Dados endereços próprios na configuração, quando consultado o status, então usa a URL configurada")]
    public async Task DadosEnderecosPropriosQuandoConsultadoStatusEntaoUsaUrlConfigurada()
    {
        // Arrange
        var configuracao = Configuracao();
        configuracao.Urls = new UrlNFCom { NFComStatusServico = "http://localhost:9999/simulador/status" };
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServicoSvrs);
        using var servicos = new ServicosNFCom(configuracao, fabrica);

        // Act
        await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.AreEqual("http://localhost:9999/simulador/status", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual(configuracao.TimeOut, fabrica.Ultima.Configuracao.TimeOut);
        Assert.AreEqual("1.00", fabrica.Ultima.Configuracao.Versao);
        Assert.AreEqual("43", fabrica.Ultima.Configuracao.CodigoIbgeEstado);
    }

    [TestMethod("Dada uma pasta de schemas na configuração, quando preparada a NFCom, então a validação usa a pasta")]
    public void DadaPastaDeSchemasNaConfiguracaoQuandoPreparadaEntaoUsaPasta()
    {
        // Arrange
        var comPastaValida = Configuracao();
        comPastaValida.DiretorioSchemas = SchemasTeste.DiretorioSaida;
        var comPastaInexistente = Configuracao();
        comPastaInexistente.DiretorioSchemas = Path.Combine(Path.GetTempPath(), "nfcom-inexistente-" + Guid.NewGuid().ToString("N"));
        using var servicosValida = new ServicosNFCom(comPastaValida, new FabricaWsdlFalsa("<x/>"));
        using var servicosInexistente = new ServicosNFCom(comPastaInexistente, new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicosValida.Preparar(NFComDadosTeste.Base());

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        Assert.ThrowsException<FileNotFoundException>(() => servicosInexistente.Preparar(NFComDadosTeste.Base()));
    }

    [TestMethod("Dada uma configuração nula, quando criada a fachada, então lança ArgumentNullException")]
    public void DadaConfiguracaoNulaQuandoCriadaEntaoLanca()
    {
        // Arrange / Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => new ServicosNFCom(null!));
    }

    /// <summary>
    /// retNFCom autorizado (cStat 100) com um tpAmb fora do domínio no protocolo: simula uma resposta que a biblioteca
    /// não consegue desserializar, embora a NFCom esteja autorizada na SEFAZ.
    /// </summary>
    private static string RetornoAutorizadoIlegivel(string chave)
    {
        return RetornosSefazTeste.RetNFCom(chave).Replace("<infProt><tpAmb>2</tpAmb>", "<infProt><tpAmb>9</tpAmb>");
    }
}
