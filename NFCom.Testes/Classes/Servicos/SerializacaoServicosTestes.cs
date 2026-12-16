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
using System.Linq;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFCom.Classes.Flags;
using NFCom.Classes.Servicos.Autorizacao;
using NFCom.Classes.Servicos.Consulta;
using NFCom.Classes.Servicos.Evento;
using NFCom.Classes.Servicos.Status;
using NFCom.Testes.Comum;
using NFCom.Utils.Extensoes;
using NFCom.Utils.Xml;

namespace NFCom.Testes.Classes.Servicos;

/// <summary>
/// Testes de serialização de ida e volta das classes dos serviços da NFCom (retNFCom, retConsSitNFCom com
/// procEventoNFCom, retEventoNFCom, retConsStatServNFCom e eventoNFCom), inclusive códigos de evento e de órgão
/// fora das enumerações.
/// </summary>
[TestClass]
public class SerializacaoServicosTestes
{
    private static string RetConsSitComEvento()
    {
        var evento = EventoDadosTeste.CancelamentoAssinado().ObterXmlString();
        var retEvento = RetornosSefazTeste.RetEventoNFCom(EventoDadosTeste.Chave);
        var protNFCom = ComposicaoXmlNFCom.ExtrairElemento(RetornosSefazTeste.RetNFCom(EventoDadosTeste.Chave), "protNFCom");
        return "<retConsSitNFCom xmlns=\"http://www.portalfiscal.inf.br/nfcom\" versao=\"1.00\"><tpAmb>2</tpAmb><verAplic>RS20240708154558</verAplic><cStat>101</cStat>"
             + "<xMotivo>Cancelamento de NFCom homologado</xMotivo><cUF>43</cUF>" + protNFCom
             + "<procEventoNFCom versao=\"1.00\">" + evento + retEvento + "</procEventoNFCom></retConsSitNFCom>";
    }

    [TestMethod("Dada a rejeição real de MG, quando desserializada e serializada de novo, então os campos são preservados")]
    public void DadaRejeicaoRealDeMgQuandoIdaEVoltaEntaoPreservaCampos()
    {
        // Arrange
        var xml = RetornosSefazTeste.RejeicaoMg231;

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetNFCom>(xml);
        var novamente = FuncoesXml.XmlStringParaClasse<RetNFCom>(FuncoesXml.ClasseParaXmlString(ret));

        // Assert
        foreach (var r in new[] { ret, novamente })
        {
            Assert.AreEqual("1.00", r.versao);
            Assert.AreEqual(TipoAmbiente.Homologacao, r.tpAmb);
            Assert.AreEqual(Estado.MG, r.cUF);
            Assert.AreEqual("W-1.11.14", r.verAplic);
            Assert.AreEqual(231, r.cStat);
            Assert.AreEqual("Rejeição: IE do emitente não vinculada ao CNPJ", r.xMotivo);
            Assert.AreEqual(RetornosSefazTeste.ChaveRejeicaoMg, r.protNFCom.infProt.chNFCom);
            Assert.AreEqual("2FJZQCV9wYNPoBhgq/ud6AL6o20=", r.protNFCom.infProt.digVal);
            Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 9, 36, 31, TimeSpan.FromHours(-3)), r.protNFCom.infProt.dhRecbto);
            Assert.IsNull(r.protNFCom.infProt.nProt);
        }
    }

    [TestMethod("Dado um retNFCom serializado a partir da classe, quando validado, então atende ao XSD")]
    public void DadoRetNFComSerializadoQuandoValidadoEntaoAtendeAoXsd()
    {
        // Arrange
        var ret = FuncoesXml.XmlStringParaClasse<RetNFCom>(RetornosSefazTeste.RetNFCom(EventoDadosTeste.Chave));

        // Act
        var xml = FuncoesXml.ClasseParaXmlString(ret);

        // Assert
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(xml));
    }

    [TestMethod("Dado um retConsSitNFCom com protNFCom e procEventoNFCom, quando desserializado, então lê o protocolo e o evento")]
    public void DadoRetConsSitComEventoQuandoDesserializadoEntaoLeProtocoloEEvento()
    {
        // Arrange
        var xml = RetConsSitComEvento();

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetConsSitNFCom>(xml);

        // Assert
        Assert.AreEqual(101, ret.cStat);
        Assert.AreEqual(Estado.RS, ret.cUF);
        Assert.AreEqual(RetornosSefazTeste.NumeroProtocolo, ret.protNFCom.infProt.nProt);
        Assert.AreEqual(1, ret.procEventoNFCom.Count);
        var proc = ret.procEventoNFCom[0];
        Assert.AreEqual("ID110111" + EventoDadosTeste.Chave + "001", proc.eventoNFCom.infEvento.Id);
        Assert.AreEqual(TipoEventoNFCom.Cancelamento, proc.eventoNFCom.infEvento.TipoEvento);
        Assert.IsInstanceOfType(proc.eventoNFCom.infEvento.detEvento.Evento, typeof(EvCancNFCom));
        Assert.AreEqual(EventoDadosTeste.JustificativaValida, ((EvCancNFCom)proc.eventoNFCom.infEvento.detEvento.Evento).xJust);
        Assert.IsNotNull(proc.eventoNFCom.Signature);
        Assert.AreEqual(135, proc.retEventoNFCom.infEvento.cStat);
        Assert.AreEqual("3312600000000002", proc.retEventoNFCom.infEvento.nProt);
    }

    [TestMethod("Dado um retConsSitNFCom com procEventoNFCom, quando serializado de novo, então o XML é idêntico e a assinatura do evento confere")]
    public void DadoRetConsSitComEventoQuandoSerializadoDeNovoEntaoIdentico()
    {
        // Arrange
        var xml = RetConsSitComEvento();

        // Act
        var novamente = FuncoesXml.ClasseParaXmlString(FuncoesXml.XmlStringParaClasse<RetConsSitNFCom>(xml));

        // Assert
        XmlTeste.AssertEquivalente(xml, novamente);
        Assert.IsTrue(CertificadoTeste.AssinaturaConfere(novamente));
    }

    [TestMethod("Dado um retEventoNFCom registrado, quando desserializado e serializado de novo, então preserva os campos e o XSD aceita")]
    public void DadoRetEventoRegistradoQuandoIdaEVoltaEntaoPreservaCampos()
    {
        // Arrange
        var xml = RetornosSefazTeste.RetEventoNFCom(EventoDadosTeste.Chave);

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetEventoNFCom>(xml);
        var serializado = FuncoesXml.ClasseParaXmlString(ret);

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(serializado));
        var inf = ret.infEvento;
        Assert.AreEqual("43", inf.cOrgao);
        Assert.AreEqual(135, inf.cStat);
        Assert.AreEqual("110111", inf.tpEvento);
        Assert.AreEqual(TipoEventoNFCom.Cancelamento, inf.TipoEvento);
        Assert.AreEqual(1, inf.nSeqEvento);
        Assert.AreEqual(new DateTimeOffset(2026, 12, 15, 11, 0, 0, TimeSpan.FromHours(-3)), inf.dhRegEvento);
    }

    [TestMethod("Dado um retEventoNFCom de rejeição sem os campos opcionais, quando serializado de novo, então os opcionais são omitidos")]
    public void DadoRetEventoRejeitadoQuandoSerializadoEntaoOmiteOpcionais()
    {
        // Arrange
        var xml = RetornosSefazTeste.RetEventoNFCom(EventoDadosTeste.Chave, 501);

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetEventoNFCom>(xml);
        var serializado = FuncoesXml.ClasseParaXmlString(ret);

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
        Assert.IsNull(ret.infEvento.nSeqEvento);
        Assert.IsNull(ret.infEvento.dhRegEvento);
        Assert.IsFalse(serializado.Contains("nSeqEvento"));
        Assert.IsFalse(serializado.Contains("dhRegEvento"));
    }

    [TestMethod("Dado um retEventoNFCom com tpEvento 999999 e cOrgao 92, quando desserializado, então não lança e TipoEvento é nulo")]
    public void DadoRetEventoComCodigosDesconhecidosQuandoDesserializadoEntaoTipoEventoNulo()
    {
        // Arrange
        var xml = RetornosSefazTeste.RetEventoNFCom(EventoDadosTeste.Chave, 135, "999999", "92");

        // Act
        var ret = FuncoesXml.XmlStringParaClasse<RetEventoNFCom>(xml);

        // Assert
        Assert.AreEqual("999999", ret.infEvento.tpEvento);
        Assert.IsNull(ret.infEvento.TipoEvento);
        Assert.AreEqual("92", ret.infEvento.cOrgao);
        XmlTeste.AssertEquivalente(xml, FuncoesXml.ClasseParaXmlString(ret));
    }

    [TestMethod("Dado um eventoNFCom com tpEvento 999999 e detalhe sem classe, quando desserializado, então guarda o código e o XML do detalhe")]
    public void DadoEventoComTipoDesconhecidoQuandoDesserializadoEntaoGuardaCodigoEDetalhe()
    {
        // Arrange
        var xml = EventoDadosTeste.Cancelamento().ObterXmlString()
            .Replace("<cOrgao>43</cOrgao>", "<cOrgao>92</cOrgao>")
            .Replace("<tpEvento>110111</tpEvento>", "<tpEvento>999999</tpEvento>")
            .Replace("<evCancNFCom>", "<evMarcacaoFisco>").Replace("</evCancNFCom>", "</evMarcacaoFisco>");

        // Act
        var evento = FuncoesXml.XmlStringParaClasse<EventoNFCom>(xml);

        // Assert
        Assert.AreEqual("999999", evento.infEvento.tpEvento);
        Assert.IsNull(evento.infEvento.TipoEvento);
        Assert.AreEqual("92", evento.infEvento.cOrgao);
        Assert.IsNull(evento.infEvento.detEvento.Evento);
        Assert.IsNotNull(evento.infEvento.detEvento.EventoNaoMapeado);
        Assert.AreEqual("evMarcacaoFisco", evento.infEvento.detEvento.EventoNaoMapeado.LocalName);
        XmlTeste.AssertEquivalente(xml, FuncoesXml.ClasseParaXmlString(evento));
    }

    [TestMethod("Dado o TipoEvento tipado, quando atribuído e lido, então converte para o código de 6 dígitos e volta")]
    [DataRow(TipoEventoNFCom.Cancelamento, "110111")]
    [DataRow(TipoEventoNFCom.VinculacaoPagamento, "110300")]
    [DataRow(TipoEventoNFCom.LiberacaoPrazoCancelamento, "240170")]
    [DataRow(TipoEventoNFCom.CancelamentoTributacaoSimplesNacional, "412141")]
    public void DadoTipoEventoQuandoAtribuidoEntaoConverteCodigo(TipoEventoNFCom tipo, string codigo)
    {
        // Arrange
        var inf = new InfEventoNFCom();

        // Act
        inf.TipoEvento = tipo;

        // Assert
        Assert.AreEqual(codigo, inf.tpEvento);
        Assert.AreEqual(tipo, inf.TipoEvento);
        Assert.AreEqual(tipo, TipoEventoNFComConversao.DeCodigo(codigo));
    }

    [TestMethod("Dados códigos vazios ou não numéricos, quando convertidos em TipoEvento, então devolve nulo")]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("ABCDEF")]
    [DataRow("-110111")]
    public void DadosCodigosInvalidosQuandoConvertidosEntaoNulo(string? codigo)
    {
        // Arrange / Act
        var tipo = TipoEventoNFComConversao.DeCodigo(codigo!);

        // Assert
        Assert.IsNull(tipo);
    }

    [TestMethod("Dado o retorno real de status de MG, quando serializado de novo, então é idêntico, inclusive dhRetorno")]
    public void DadoStatusRealDeMgQuandoSerializadoDeNovoEntaoIdentico()
    {
        // Arrange
        var xml = RetornosSefazTeste.StatusServicoMg;

        // Act
        var serializado = FuncoesXml.ClasseParaXmlString(FuncoesXml.XmlStringParaClasse<RetConsStatServNFCom>(xml));

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
    }

    [TestMethod("Dado o retorno real de status da SVRS, quando serializado de novo, então é idêntico e omite dhRetorno")]
    public void DadoStatusRealDaSvrsQuandoSerializadoDeNovoEntaoIdentico()
    {
        // Arrange
        var xml = RetornosSefazTeste.StatusServicoSvrs;

        // Act
        var serializado = FuncoesXml.ClasseParaXmlString(FuncoesXml.XmlStringParaClasse<RetConsStatServNFCom>(xml));

        // Assert
        XmlTeste.AssertEquivalente(xml, serializado);
    }
    [TestMethod("Dado o retConsSitNFCom com evento no formato da classe, quando validado no XSD, então o XSD recusa porque o procEventoNFCom admite um único elemento (xs:any)")]
    public void DadoRetConsSitComEventoQuandoValidadoNoXsdEntaoRecusaPorXsAnyUnico()
    {
        // Arrange
        // O XSD oficial (consSitNFComTiposBasico_v1.00.xsd) define retConsSitNFCom/procEventoNFCom com um único
        // xs:any ("Retornar procEventoNFCom da versão correspondente"). A classe tipa o conteúdo como
        // eventoNFCom + retEventoNFCom (padrão da NF-e); o teste registra a divergência até haver um retorno real.
        var xml = RetConsSitComEvento();

        // Act
        var erros = SchemasTeste.Validador.Validar(xml);

        // Assert
        Assert.IsTrue(erros.Any(e => e.Contains("procEventoNFCom") && e.Contains("retEventoNFCom")), string.Join(" | ", erros));
    }
}
