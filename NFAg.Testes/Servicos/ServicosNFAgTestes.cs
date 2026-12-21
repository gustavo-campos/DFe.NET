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
using NFAg.Classes.Flags;
using NFAg.Classes.Servicos.Evento;
using NFAg.Classes.Tributacao;
using NFAg.Servicos;
using NFAg.Servicos.Configuracao;
using NFAg.Servicos.Retornos;
using NFAg.Servicos.Wsdl;
using NFAg.Testes.Comum;
using NFAg.Testes.Servicos.Dubles;
using NFAg.Utils.Enderecos;
using NFAg.Utils.Extensoes;
using NFAg.Utils.Validacao;
using NFAgDocumento = NFAg.Classes.NFAg;

namespace NFAg.Testes.Servicos;

/// <summary>
/// Testes de <see cref="ServicosNFAg"/> com uma fábrica de clientes SOAP simulada (<see cref="FabricaWsdlFalsa"/>):
/// preparação, autorização síncrona, envio de XML assinado, consultas, cancelamento, certificado ausente e
/// desligamento da validação de schema.
/// </summary>
[TestClass]
public class ServicosNFAgTestes
{
    private const string NamespaceNFAg = "http://www.portalfiscal.inf.br/nfag";
    /// <summary>Chave de uma NFAg de emitente de MG (cUF 31), modelo 75: a UF não muda o autorizador (SVRS).</summary>
    private const string ChaveMg = "31261208698543000136750018973381901027711972";
    private static readonly DateTimeOffset DataEvento = new DateTimeOffset(2026, 12, 15, 11, 0, 0, TimeSpan.FromHours(-3));

    private static ConfiguracaoServicoNFAg Configuracao(Estado uf = Estado.RS)
    {
        return new ConfiguracaoServicoNFAg { cUF = uf, tpAmb = TipoAmbiente.Homologacao, Certificado = CertificadoTeste.Certificado };
    }

    private static NFAgDocumento NFAgDe(Estado uf, string cMun)
    {
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.ide.cUF = uf;
        nfag.infNFAg.ide.cMunFG = cMun;
        nfag.infNFAg.emit.enderEmit.UF = uf;
        nfag.infNFAg.emit.enderEmit.cMun = cMun;
        return nfag;
    }

    private static string ChaveEnviada(XmlNode enviado)
    {
        var documento = enviado as XmlDocument ?? enviado.OwnerDocument!;
        var infNFAg = (XmlElement)documento.GetElementsByTagName("infNFAg", NamespaceNFAg)[0]!;
        return infNFAg.GetAttribute("Id").Substring(ExtNFAg.PrefixoId.Length);
    }

    private static string Texto(XmlNode enviado, string elemento)
    {
        var documento = enviado as XmlDocument ?? enviado.OwnerDocument!;
        return documento.GetElementsByTagName(elemento, NamespaceNFAg)[0]!.InnerText;
    }

    private static string OuterXml(XmlNode enviado)
    {
        return enviado is XmlDocument documento ? documento.DocumentElement!.OuterXml : enviado.OuterXml;
    }

    [TestMethod("Dada uma NFAg do RS, quando preparada, então devolve XML assinado, válido no XSD e com o QR Code da SVRS em homologação")]
    public void DadaNFAgDoRsQuandoPreparadaEntaoXmlAssinadoValidoComQrCode()
    {
        // Arrange
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.versao = null;
        using var servicos = new ServicosNFAg(Configuracao(), new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicos.Preparar(nfag);

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        Assert.AreEqual("1.00", nfag.infNFAg.versao, "Versão do leiaute preenchida pela configuração.");
        Assert.AreEqual("https://dfe-portal.svrs.rs.gov.br/nfag/qrCode?chNFAg=" + nfag.ObterChave() + "&tpAmb=2", nfag.infNFAgSupl.qrCodNFAg);
    }

    [TestMethod("Dada uma NFAg de MG, quando preparada, então o QR Code usa a URL da SVRS, único autorizador")]
    public void DadaNFAgDeMgQuandoPreparadaEntaoQrCodeDaSvrs()
    {
        // Arrange
        var nfag = NFAgDe(Estado.MG, "3106200");
        using var servicos = new ServicosNFAg(Configuracao(Estado.RS), new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicos.Preparar(nfag);

        // Assert
        StringAssert.Contains(xml, "<qrCodNFAg>https://dfe-portal.svrs.rs.gov.br/nfag/qrCode?chNFAg=31");
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
    }

    [TestMethod("Dada uma NFAg sem ide, quando preparada, então lança ArgumentException")]
    public void DadaNFAgSemIdeQuandoPreparadaEntaoLanca()
    {
        // Arrange
        using var servicos = new ServicosNFAg(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var nfag = NFAgDadosTeste.Base();
        nfag.infNFAg.ide = null;

        // Act / Assert
        Assert.ThrowsException<ArgumentException>(() => servicos.Preparar(nfag));
        Assert.ThrowsException<ArgumentException>(() => servicos.Preparar(null!));
    }

    [TestMethod("Dado um retNFAg com cStat 100, quando autorizada de forma assíncrona, então Autorizada é verdadeiro e o nfagProc é válido no XSD")]
    public async Task DadoRetornoAutorizadoQuandoAutorizadaAsyncEntaoProcValido()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNFAg(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);
        var nfag = NFAgDadosTeste.Base();

        // Act
        var retorno = await servicos.AutorizarAsync(nfag);

        // Assert
        Assert.IsTrue(retorno.Autorizada);
        Assert.IsNotNull(retorno.ProcXml);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.ProcXml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(retorno.ProcXml));
        Assert.AreEqual(RetornosSefazTeste.NumeroProtocolo, retorno.Retorno.protNFAg.infProt.nProt);
        Assert.AreEqual(nfag.ObterChave(), retorno.Retorno.protNFAg.infProt.chNFAg);
        Assert.AreEqual(1, fabrica.Chamadas.Count);
        Assert.AreEqual(ServicoNFAg.Recepcao, fabrica.Ultima.Servico);
        Assert.IsTrue(fabrica.Ultima.Assincrona);
        Assert.AreEqual(EnderecadorNFAg.ObterUrls(Estado.RS, TipoAmbiente.Homologacao).NFAgRecepcao, fabrica.Ultima.Configuracao.Url);
        Assert.IsNull(fabrica.Ultima.Contrato, "SVRS usa o contrato padrão.");
        Assert.AreSame(CertificadoTeste.Certificado, fabrica.Ultima.Configuracao.CertificadoDigital);
        Assert.AreEqual(retorno.EnvioXml, OuterXml(fabrica.Ultima.Enviado));
    }

    [TestMethod("Dado um retNFAg com cStat 100, quando autorizada de forma síncrona, então usa Executar e monta o nfagProc")]
    public void DadoRetornoAutorizadoQuandoAutorizadaSincronaEntaoProcValido()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNFAg(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act
        var retorno = servicos.Autorizar(NFAgDadosTeste.Base());

        // Assert
        Assert.IsTrue(retorno.Autorizada);
        Assert.IsFalse(fabrica.Ultima.Assincrona);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.ProcXml));
    }

    [TestMethod("Dado um retNFAg com cStat 150, quando autorizada, então é considerada autorizada fora de prazo")]
    public async Task DadoRetornoAutorizadoForaDePrazoQuandoAutorizadaEntaoAutorizada()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNFAg(ChaveEnviada(enviado), 150, "Autorizado o uso da NFAg, autorização fora de prazo"));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act
        var retorno = await servicos.AutorizarAsync(NFAgDadosTeste.Base());

        // Assert
        Assert.IsTrue(retorno.Autorizada);
        Assert.IsNotNull(retorno.ProcXml);
    }

    [TestMethod("Dada a rejeição 203, quando autorizada, então Autorizada é falso, não há nfagProc e a recepção vai à SVRS")]
    public async Task DadaRejeicaoQuandoAutorizadaEntaoNaoAutorizada()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.Rejeicao);
        using var servicos = new ServicosNFAg(Configuracao(Estado.MG), fabrica);
        var nfag = NFAgDe(Estado.MG, "3169406");

        // Act
        var retorno = await servicos.AutorizarAsync(nfag);

        // Assert
        Assert.IsFalse(retorno.Autorizada);
        Assert.IsNull(retorno.ProcXml);
        Assert.AreEqual(203, retorno.Retorno.cStat);
        Assert.AreEqual(203, retorno.Retorno.protNFAg.infProt.cStat);
        Assert.AreEqual("Rejeição: Emissor não habilitado para emissão da NFAg", retorno.Retorno.xMotivo);
        Assert.AreEqual(RetornosSefazTeste.Rejeicao, retorno.RetornoXml);
        Assert.AreEqual("https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgRecepcao/NFAgRecepcao.asmx", fabrica.Ultima.Configuracao.Url);
        Assert.IsNull(fabrica.Ultima.Contrato, "A SVRS usa o contrato SOAP padrão.");
    }

    [TestMethod("Dado um retNFAg de rejeição sem protNFAg, quando autorizada, então Autorizada é falso")]
    public async Task DadoRetornoSemProtocoloQuandoAutorizadaEntaoNaoAutorizada()
    {
        // Arrange
        const string retNFAg = "<retNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><cUF>43</cUF><verAplic>RS20240708154558</verAplic><cStat>215</cStat><xMotivo>Rejeição: Falha no schema XML</xMotivo></retNFAg>";
        using var servicos = new ServicosNFAg(Configuracao(), new FabricaWsdlFalsa(retNFAg));

        // Act
        var retorno = await servicos.AutorizarAsync(NFAgDadosTeste.Base());

        // Assert
        Assert.IsFalse(retorno.Autorizada);
        Assert.IsNull(retorno.ProcXml);
        Assert.IsNull(retorno.Retorno.protNFAg);
    }

    [TestMethod("Dado um retNFAg com cStat 100 que a biblioteca não consegue ler, quando autorizada de forma assíncrona, então lança RetornoNaoProcessadoNFAgException com o XML enviado e a resposta bruta")]
    public async Task DadoRetornoAutorizadoIlegivelQuandoAutorizadaAsyncEntaoLancaComRespostaBruta()
    {
        // Arrange
        string? respostaSefaz = null;
        var fabrica = new FabricaWsdlFalsa(enviado => respostaSefaz = RetornoAutorizadoIlegivel(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act
        var excecao = await Assert.ThrowsExceptionAsync<RetornoNaoProcessadoNFAgException>(() => servicos.AutorizarAsync(NFAgDadosTeste.Base()));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(OuterXml(fabrica.Ultima.Enviado), excecao.EnvioXml);
        Assert.IsNotNull(excecao.InnerException);
        StringAssert.Contains(excecao.Message, "RetornoXml");
    }

    [TestMethod("Dado um retNFAg com cStat 100 que a biblioteca não consegue ler, quando autorizada de forma síncrona, então lança RetornoNaoProcessadoNFAgException com a resposta bruta")]
    public void DadoRetornoAutorizadoIlegivelQuandoAutorizadaSincronaEntaoLancaComRespostaBruta()
    {
        // Arrange
        string? respostaSefaz = null;
        var fabrica = new FabricaWsdlFalsa(enviado => respostaSefaz = RetornoAutorizadoIlegivel(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act
        var excecao = Assert.ThrowsException<RetornoNaoProcessadoNFAgException>(() => servicos.Autorizar(NFAgDadosTeste.Base()));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(OuterXml(fabrica.Ultima.Enviado), excecao.EnvioXml);
        Assert.IsNotNull(excecao.InnerException);
    }

    [TestMethod("Dado um XML assinado e um retNFAg ilegível, quando enviado, então lança RetornoNaoProcessadoNFAgException com o XML informado e a resposta bruta")]
    public async Task DadoXmlAssinadoERetornoIlegivelQuandoEnviadoEntaoLancaComRespostaBruta()
    {
        // Arrange
        using var preparador = new ServicosNFAg(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var xmlAssinado = preparador.Preparar(NFAgDadosTeste.Base());
        string? respostaSefaz = null;
        using var servicos = new ServicosNFAg(Configuracao(), new FabricaWsdlFalsa(enviado => respostaSefaz = RetornoAutorizadoIlegivel(ChaveEnviada(enviado))));

        // Act
        var excecao = await Assert.ThrowsExceptionAsync<RetornoNaoProcessadoNFAgException>(() => servicos.EnviarXmlAssinadoAsync(xmlAssinado));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(xmlAssinado, excecao.EnvioXml);
    }

    [TestMethod("Dado um XML já assinado, quando enviado, então o XML enviado é exatamente o informado e a URL é da UF do documento")]
    public async Task DadoXmlAssinadoQuandoEnviadoEntaoEnviaExatamenteOInformado()
    {
        // Arrange
        using var preparador = new ServicosNFAg(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var xml = preparador.Preparar(NFAgDe(Estado.MG, "3106200"));
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetNFAg(ChaveEnviada(enviado)));
        using var servicos = new ServicosNFAg(Configuracao(Estado.RS), fabrica);

        // Act
        var retorno = await servicos.EnviarXmlAssinadoAsync(xml);

        // Assert
        Assert.AreEqual(xml, OuterXml(fabrica.Ultima.Enviado));
        Assert.AreEqual(xml, retorno.EnvioXml);
        Assert.AreEqual("https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgRecepcao/NFAgRecepcao.asmx", fabrica.Ultima.Configuracao.Url);
        Assert.IsTrue(retorno.Autorizada);
        StringAssert.Contains(retorno.ProcXml, xml);
    }

    [TestMethod("Dado um XML assinado inválido no XSD, quando enviado, então lança ValidacaoSchemaNFAgException sem chamar o webservice")]
    public async Task DadoXmlAssinadoInvalidoQuandoEnviadoEntaoLancaSemChamar()
    {
        // Arrange
        using var preparador = new ServicosNFAg(Configuracao(), new FabricaWsdlFalsa("<x/>"));
        var xml = preparador.Preparar(NFAgDadosTeste.Base()).Replace("<verProc>Teste 1.0</verProc>", string.Empty);
        var fabrica = new FabricaWsdlFalsa("<x/>");
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ValidacaoSchemaNFAgException>(() => servicos.EnviarXmlAssinadoAsync(xml));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dada uma chave de MG, quando consultada a situação, então envia consSitNFAg com a chave e o tpAmb à SVRS")]
    public async Task DadaChaveDeMgQuandoConsultadaSituacaoEntaoEnviaConsultaASvrs()
    {
        // Arrange
        const string retorno = "<retConsSitNFAg xmlns=\"http://www.portalfiscal.inf.br/nfag\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>RS20261215100000</verAplic><cStat>217</cStat><xMotivo>Rejeição: NFAg não consta na base de dados da SEFAZ</xMotivo><cUF>31</cUF></retConsSitNFAg>";
        var fabrica = new FabricaWsdlFalsa(retorno);
        using var servicos = new ServicosNFAg(Configuracao(Estado.RS), fabrica);

        // Act
        var resultado = await servicos.ConsultarSituacaoAsync(ChaveMg);

        // Assert
        Assert.AreEqual(ServicoNFAg.Consulta, fabrica.Ultima.Servico);
        Assert.AreEqual("https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgConsulta/NFAgConsulta.asmx", fabrica.Ultima.Configuracao.Url);
        Assert.IsNull(fabrica.Ultima.Contrato);
        Assert.AreEqual("consSitNFAg", (fabrica.Ultima.Enviado as XmlDocument)!.DocumentElement!.LocalName);
        Assert.AreEqual(ChaveMg, Texto(fabrica.Ultima.Enviado, "chNFAg"));
        Assert.AreEqual("2", Texto(fabrica.Ultima.Enviado, "tpAmb"));
        Assert.AreEqual("CONSULTAR", Texto(fabrica.Ultima.Enviado, "xServ"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(resultado.EnvioXml));
        Assert.AreEqual(217, resultado.Retorno.cStat);
        Assert.AreEqual(Estado.MG, resultado.Retorno.cUF);
    }

    [TestMethod("Dada uma chave inválida, quando consultada a situação, então lança ArgumentException sem chamar o webservice")]
    [DataRow(null)]
    [DataRow("3126120869854300013675001897338190102771197")]
    [DataRow("00261208698543000136750018973381901027711972")]
    [DataRow("AB261208698543000136750018973381901027711972")]
    public async Task DadaChaveInvalidaQuandoConsultadaSituacaoEntaoLanca(string? chave)
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa("<x/>");
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => servicos.ConsultarSituacaoAsync(chave!));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dado um retorno de status com dhRetorno, quando consultado o status por emitente de MG, então interpreta cStat, cUF, tMed e dhRetorno e chama a SVRS")]
    public async Task DadoRetornoDeStatusComDhRetornoQuandoConsultadoEntaoInterpreta()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServicoComRetorno);
        using var servicos = new ServicosNFAg(Configuracao(Estado.MG), fabrica);

        // Act
        var resultado = await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.AreEqual(ServicoNFAg.StatusServico, fabrica.Ultima.Servico);
        Assert.AreEqual("https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgStatusServico/NFAgStatusServico.asmx", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual("STATUS", Texto(fabrica.Ultima.Enviado, "xServ"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(resultado.EnvioXml));
        var ret = resultado.Retorno;
        Assert.AreEqual(107, ret.cStat);
        Assert.AreEqual("Serviço em Operação", ret.xMotivo);
        Assert.AreEqual(Estado.RS, ret.cUF);
        Assert.AreEqual(TipoAmbiente.Homologacao, ret.tpAmb);
        Assert.AreEqual("RS20261215100000", ret.verAplic);
        Assert.AreEqual(1, ret.tMed);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 9, 35, 12, TimeSpan.FromHours(-3)), ret.dhRecbto);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 9, 35, 12, TimeSpan.FromHours(-3)), ret.dhRetorno);
        Assert.AreEqual(RetornosSefazTeste.StatusServicoComRetorno, resultado.RetornoXml);
    }

    [TestMethod("Dado um retorno de status da SVRS sem dhRetorno, quando consultado o status, então interpreta e preserva o xMotivo")]
    public async Task DadoRetornoDeStatusSemDhRetornoQuandoConsultadoEntaoInterpreta()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServico);
        using var servicos = new ServicosNFAg(Configuracao(Estado.RS), fabrica);

        // Act
        var resultado = await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.AreEqual("https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgStatusServico/NFAgStatusServico.asmx", fabrica.Ultima.Configuracao.Url);
        var ret = resultado.Retorno;
        Assert.AreEqual(107, ret.cStat);
        Assert.AreEqual("Serviço em Operação ", ret.xMotivo);
        Assert.AreEqual(Estado.RS, ret.cUF);
        Assert.AreEqual(1, ret.tMed);
        Assert.IsNull(ret.dhRetorno);
        Assert.IsNull(ret.xObs);
    }

    [TestMethod("Dada uma chave de MG e um retorno 135, quando cancelada, então envia eventoNFAg 110111 assinado à SVRS, com cOrgao da UF do emitente, e devolve o procEventoNFAg válido")]
    public async Task DadaChaveDeMgERetorno135QuandoCanceladaEntaoEnviaEventoEDevolveProc()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(_ => RetornosSefazTeste.RetEventoNFAg(ChaveMg, 135, "110111", "31"));
        using var servicos = new ServicosNFAg(Configuracao(Estado.RS), fabrica);

        // Act
        var retorno = await servicos.CancelarAsync(ChaveMg, "08698543000136", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento);

        // Assert
        var enviado = fabrica.Ultima.Enviado;
        Assert.AreEqual(ServicoNFAg.RecepcaoEvento, fabrica.Ultima.Servico);
        Assert.AreEqual("https://nfag-homologacao.svrs.rs.gov.br/WS/NFAgRecepcaoEvento/NFAgRecepcaoEvento.asmx", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual("eventoNFAg", (enviado as XmlDocument)!.DocumentElement!.LocalName);
        Assert.AreEqual("110111", Texto(enviado, "tpEvento"));
        Assert.AreEqual("31", Texto(enviado, "cOrgao"));
        Assert.AreEqual("1", Texto(enviado, "nSeqEvento"));
        Assert.AreEqual("08698543000136", Texto(enviado, "CNPJ"));
        Assert.AreEqual("2026-12-15T11:00:00-03:00", Texto(enviado, "dhEvento"));
        Assert.AreEqual("ID110111" + ChaveMg + "001", ((XmlElement)(enviado as XmlDocument)!.GetElementsByTagName("infEvento", NamespaceNFAg)[0]!).GetAttribute("Id"));
        Assert.AreEqual(RetornosSefazTeste.NumeroProtocolo, Texto(enviado, "nProt"));
        Assert.AreEqual(EventoDadosTeste.JustificativaValida, Texto(enviado, "xJust"));
        Assert.AreEqual("Cancelamento", Texto(enviado, "descEvento"));
        Assert.AreEqual(0, (enviado as XmlDocument)!.GetElementsByTagName("infPAA", NamespaceNFAg).Count, "Sem cnpjPAA, o grupo infPAA não vai (regra K18).");
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(retorno.EnvioXml));
        Assert.IsTrue(retorno.Registrado);
        Assert.IsNotNull(retorno.ProcXml);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.ProcXml));
        Assert.AreEqual(TipoEventoNFAg.Cancelamento, retorno.Retorno.infEvento.TipoEvento);
    }

    [TestMethod("Dada uma NFAg faturada por terceiro (tpFat = 2), quando cancelada com o CNPJ do PAA, então o evento leva infEvento/infPAA, assinado e válido no XSD")]
    public async Task DadaNFAgFaturadaPorTerceiroQuandoCanceladaComCnpjPaaEntaoEventoLevaInfPaa()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave, 135, "110111"));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act
        var retorno = await servicos.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento, cnpjPAA: "11222333000181");

        // Assert
        Assert.AreEqual("11222333000181", Texto(fabrica.Ultima.Enviado, "CNPJPAA"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.EnvioXml));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(retorno.EnvioXml));
    }

    [TestMethod("Dado o CNPJ do PAA, quando vinculado o pagamento ou cancelada a vinculação, então os dois eventos levam infEvento/infPAA válido no XSD")]
    public async Task DadoCnpjPaaQuandoVinculadoOuCanceladaVinculacaoEntaoEventosLevamInfPaa()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(enviado => RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave, 135, Texto(enviado, "tpEvento")));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);
        var pagamento = new PagamentoRTC { nPag = "1", idTransacao = "TX1", tpMeioPgto = "17", CNPJReceb = "12345678000190", CNPJBasePSP = "12345678" };

        // Act
        var vinculacao = await servicos.VincularPagamentoAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, pagamento, 1, DataEvento, "11222333000181");
        var envioVinculacao = fabrica.Ultima.Enviado;
        var cancelamento = await servicos.CancelarVinculacaoPagamentoAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, RetornosSefazTeste.NumeroProtocolo, 2, DataEvento, "11222333000181");

        // Assert
        Assert.AreEqual("11222333000181", Texto(envioVinculacao, "CNPJPAA"));
        Assert.AreEqual("11222333000181", Texto(fabrica.Ultima.Enviado, "CNPJPAA"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(vinculacao.EnvioXml));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(cancelamento.EnvioXml));
    }

    [TestMethod("Dada uma NFAg autorizada, quando vinculado o pagamento, então envia o evento 110300 com o pgto, válido no XSD")]
    public async Task DadaNFAgAutorizadaQuandoVinculadoPagamentoEntaoEnviaEvento110300()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave, 135, "110300"));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);
        var pagamento = new PagamentoRTC { nPag = "1", idTransacao = "TX1", tpMeioPgto = "17", CNPJReceb = "12345678000190", CNPJBasePSP = "12345678" };

        // Act
        var retorno = await servicos.VincularPagamentoAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, pagamento, 2, DataEvento);

        // Assert
        var enviado = fabrica.Ultima.Enviado;
        Assert.AreEqual(ServicoNFAg.RecepcaoEvento, fabrica.Ultima.Servico);
        Assert.AreEqual("110300", Texto(enviado, "tpEvento"));
        Assert.AreEqual("2", Texto(enviado, "nSeqEvento"));
        Assert.AreEqual("Vinculação do Pagamento", Texto(enviado, "descEvento"));
        StringAssert.Contains(retorno.EnvioXml, "idTransacao=\"TX1\"");
        Assert.AreEqual("ID110300" + EventoDadosTeste.Chave + "002", ((XmlElement)(enviado as XmlDocument)!.GetElementsByTagName("infEvento", NamespaceNFAg)[0]!).GetAttribute("Id"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.EnvioXml));
        Assert.IsTrue(retorno.Registrado);
    }

    [TestMethod("Dada uma vinculação registrada, quando cancelada a vinculação, então envia o evento 110301 com os dois protocolos, válido no XSD")]
    public async Task DadaVinculacaoQuandoCanceladaEntaoEnviaEvento110301()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave, 135, "110301"));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act
        var retorno = await servicos.CancelarVinculacaoPagamentoAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, "3432600000000099", 1, DataEvento);

        // Assert
        var enviado = fabrica.Ultima.Enviado;
        Assert.AreEqual("110301", Texto(enviado, "tpEvento"));
        Assert.AreEqual("3432600000000099", Texto(enviado, "nProtVincPgto"));
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.EnvioXml));
        Assert.IsTrue(retorno.Registrado);
    }

    [TestMethod("Dado um pagamento nulo, quando vinculado, então lança ArgumentNullException sem chamar a SEFAZ")]
    public async Task DadoPagamentoNuloQuandoVinculadoEntaoLanca()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa("<x/>");
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ArgumentNullException>(() => servicos.VincularPagamentoAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, null!));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dado um retorno de rejeição do evento, quando cancelada, então Registrado é falso e não há procEventoNFAg")]
    public async Task DadoRetornoDeRejeicaoQuandoCanceladaEntaoSemProc()
    {
        // Arrange
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave, 501));
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act
        var retorno = await servicos.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento);

        // Assert
        Assert.IsFalse(retorno.Registrado);
        Assert.IsNull(retorno.ProcXml);
        Assert.AreEqual(501, retorno.Retorno.infEvento.cStat);
        Assert.AreEqual("43", Texto(fabrica.Ultima.Enviado, "cOrgao"));
    }

    [TestMethod("Dado um retEventoNFAg 135 que a biblioteca não consegue ler, quando cancelada, então lança RetornoNaoProcessadoNFAgException com o evento enviado e a resposta bruta")]
    public async Task DadoRetornoDeEventoIlegivelQuandoCanceladaEntaoLancaComRespostaBruta()
    {
        // Arrange
        var respostaSefaz = RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave).Replace("<infEvento><tpAmb>2</tpAmb>", "<infEvento><tpAmb>9</tpAmb>");
        var fabrica = new FabricaWsdlFalsa(respostaSefaz);
        using var servicos = new ServicosNFAg(Configuracao(), fabrica);

        // Act
        var excecao = await Assert.ThrowsExceptionAsync<RetornoNaoProcessadoNFAgException>(() => servicos.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento));

        // Assert
        Assert.AreEqual(respostaSefaz, excecao.RetornoXml);
        Assert.AreEqual(OuterXml(fabrica.Ultima.Enviado), excecao.EnvioXml);
        Assert.IsNotNull(excecao.InnerException);
    }

    [TestMethod("Dada uma chave inválida, quando cancelada, então lança ArgumentException")]
    public async Task DadaChaveInvalidaQuandoCanceladaEntaoLanca()
    {
        // Arrange
        using var servicos = new ServicosNFAg(Configuracao(), new FabricaWsdlFalsa("<x/>"));

        // Act / Assert
        await Assert.ThrowsExceptionAsync<ArgumentException>(() => servicos.CancelarAsync("123", "12345678000190", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida));
    }

    [TestMethod("Dada uma configuração sem certificado, quando chamados os serviços, então lança InvalidOperationException sem chamar o webservice")]
    public async Task DadaConfiguracaoSemCertificadoQuandoChamadosEntaoLanca()
    {
        // Arrange
        var configuracao = Configuracao();
        configuracao.Certificado = null;
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServico);
        using var servicos = new ServicosNFAg(configuracao, fabrica);

        // Act / Assert
        Assert.ThrowsException<InvalidOperationException>(() => servicos.Preparar(NFAgDadosTeste.Base()));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.AutorizarAsync(NFAgDadosTeste.Base()));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.ConsultarStatusServicoAsync());
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.ConsultarSituacaoAsync(ChaveMg));
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => servicos.CancelarAsync(ChaveMg, "08698543000136", RetornosSefazTeste.NumeroProtocolo, EventoDadosTeste.JustificativaValida, DataEvento));
        Assert.AreEqual(0, fabrica.Chamadas.Count);
    }

    [TestMethod("Dada uma NFAg fora do XSD, quando preparada com ValidarSchemas desligado, então não valida; ligado, lança")]
    public void DadaNFAgForaDoXsdQuandoPreparadaSemValidacaoEntaoNaoValida()
    {
        // Arrange
        var semValidacao = Configuracao();
        semValidacao.ValidarSchemas = false;
        var nfagSemValidacao = NFAgDadosTeste.Base();
        nfagSemValidacao.infNFAg.ide.verProc = null;
        var nfagComValidacao = NFAgDadosTeste.Base();
        nfagComValidacao.infNFAg.ide.verProc = null;
        using var servicosSemValidacao = new ServicosNFAg(semValidacao, new FabricaWsdlFalsa("<x/>"));
        using var servicosComValidacao = new ServicosNFAg(Configuracao(), new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicosSemValidacao.Preparar(nfagSemValidacao);

        // Assert
        Assert.IsFalse(xml.Contains("<verProc>"));
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(xml));
        var excecao = Assert.ThrowsException<ValidacaoSchemaNFAgException>(() => servicosComValidacao.Preparar(nfagComValidacao));
        StringAssert.Contains(excecao.Message, "verProc");
    }

    [TestMethod("Dado um cancelamento com xJust curto, quando cancelado com ValidarSchemas desligado, então envia; ligado, lança pelo schema do evento")]
    public async Task DadoCancelamentoComXJustCurtoQuandoCanceladoEntaoValidacaoDecide()
    {
        // Arrange
        var semValidacao = Configuracao();
        semValidacao.ValidarSchemas = false;
        var fabricaSem = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave, 501));
        var fabricaCom = new FabricaWsdlFalsa(RetornosSefazTeste.RetEventoNFAg(EventoDadosTeste.Chave, 501));
        using var servicosSem = new ServicosNFAg(semValidacao, fabricaSem);
        using var servicosCom = new ServicosNFAg(Configuracao(), fabricaCom);

        // Act
        await servicosSem.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, "curta", DataEvento);

        // Assert
        Assert.AreEqual(1, fabricaSem.Chamadas.Count);
        var excecao = await Assert.ThrowsExceptionAsync<ValidacaoSchemaNFAgException>(() =>
            servicosCom.CancelarAsync(EventoDadosTeste.Chave, "12345678000190", RetornosSefazTeste.NumeroProtocolo, "curta", DataEvento));
        StringAssert.Contains(excecao.Message, "detEvento/evCancNFAg");
        Assert.AreEqual(0, fabricaCom.Chamadas.Count);
    }

    [TestMethod("Dados endereços próprios na configuração, quando consultado o status, então usa a URL configurada")]
    public async Task DadosEnderecosPropriosQuandoConsultadoStatusEntaoUsaUrlConfigurada()
    {
        // Arrange
        var configuracao = Configuracao();
        configuracao.Urls = new UrlNFAg { NFAgStatusServico = "http://localhost:9999/simulador/status" };
        var fabrica = new FabricaWsdlFalsa(RetornosSefazTeste.StatusServico);
        using var servicos = new ServicosNFAg(configuracao, fabrica);

        // Act
        await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.AreEqual("http://localhost:9999/simulador/status", fabrica.Ultima.Configuracao.Url);
        Assert.AreEqual(configuracao.TimeOut, fabrica.Ultima.Configuracao.TimeOut);
        Assert.AreEqual("1.00", fabrica.Ultima.Configuracao.Versao);
        Assert.AreEqual("43", fabrica.Ultima.Configuracao.CodigoIbgeEstado);
    }

    [TestMethod("Dada uma pasta de schemas na configuração, quando preparada a NFAg, então a validação usa a pasta")]
    public void DadaPastaDeSchemasNaConfiguracaoQuandoPreparadaEntaoUsaPasta()
    {
        // Arrange
        var comPastaValida = Configuracao();
        comPastaValida.DiretorioSchemas = SchemasTeste.DiretorioSaida;
        var comPastaInexistente = Configuracao();
        comPastaInexistente.DiretorioSchemas = Path.Combine(Path.GetTempPath(), "nfag-inexistente-" + Guid.NewGuid().ToString("N"));
        using var servicosValida = new ServicosNFAg(comPastaValida, new FabricaWsdlFalsa("<x/>"));
        using var servicosInexistente = new ServicosNFAg(comPastaInexistente, new FabricaWsdlFalsa("<x/>"));

        // Act
        var xml = servicosValida.Preparar(NFAgDadosTeste.Base());

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
        Assert.ThrowsException<FileNotFoundException>(() => servicosInexistente.Preparar(NFAgDadosTeste.Base()));
    }

    [TestMethod("Dada uma configuração nula, quando criada a fachada, então lança ArgumentNullException")]
    public void DadaConfiguracaoNulaQuandoCriadaEntaoLanca()
    {
        // Arrange / Act / Assert
        Assert.ThrowsException<ArgumentNullException>(() => new ServicosNFAg(null!));
    }

    /// <summary>
    /// retNFAg autorizado (cStat 100) com um tpAmb fora do domínio no protocolo: simula uma resposta que a biblioteca
    /// não consegue desserializar, embora a NFAg esteja autorizada na SEFAZ.
    /// </summary>
    private static string RetornoAutorizadoIlegivel(string chave)
    {
        return RetornosSefazTeste.RetNFAg(chave).Replace("<infProt><tpAmb>2</tpAmb>", "<infProt><tpAmb>9</tpAmb>");
    }
}
