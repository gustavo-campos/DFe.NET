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
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFAg.Utils.Enderecos;

namespace NFAg.Testes.Utils.Enderecos;

/// <summary>
/// Testes de <see cref="EnderecadorNFAg"/>: a SVRS é o único autorizador da NFAg (MOC Visão Geral 1.00l, §3.8 e cap. 12) e
/// os endereços seguem os <c>?wsdl</c> publicados (pasta <c>Wsdl</c> do projeto NFAg.Wsdl).
/// </summary>
[TestClass]
public class EnderecadorNFAgTestes
{
    [TestMethod("Dada qualquer UF, quando obtido o autorizador, então devolve a SVRS")]
    public void DadaQualquerUfQuandoObtidoAutorizadorEntaoDevolveSvrs()
    {
        // Arrange
        var ufs = Enum.GetValues(typeof(Estado)).Cast<Estado>().ToList();

        // Act
        var naoSvrs = ufs.Where(uf => EnderecadorNFAg.ObterAutorizador(uf) != AutorizadorNFAg.SVRS).ToList();

        // Assert
        Assert.IsTrue(ufs.Count >= 27);
        Assert.AreEqual(0, naoSvrs.Count, "UFs fora da SVRS: " + string.Join(", ", naoSvrs));
    }

    [TestMethod("Dado o ambiente, quando obtidas as URLs da SVRS, então devolve os endereços publicados nos WSDLs da NFAg")]
    [DataRow(TipoAmbiente.Producao, "https://nfag.svrs.rs.gov.br/WS/")]
    [DataRow(TipoAmbiente.Homologacao, "https://nfag-homologacao.svrs.rs.gov.br/WS/")]
    public void DadoAmbienteQuandoObtidasUrlsEntaoDevolveEnderecosDosWsdls(TipoAmbiente ambiente, string baseUrl)
    {
        // Arrange / Act
        var urls = EnderecadorNFAg.ObterUrls(AutorizadorNFAg.SVRS, ambiente);

        // Assert
        Assert.AreEqual(AutorizadorNFAg.SVRS, urls.Autorizador);
        Assert.AreEqual(baseUrl + "NFAgRecepcao/NFAgRecepcao.asmx", urls.NFAgRecepcao);
        Assert.AreEqual(baseUrl + "NFAgConsulta/NFAgConsulta.asmx", urls.NFAgConsulta);
        Assert.AreEqual(baseUrl + "NFAgStatusServico/NFAgStatusServico.asmx", urls.NFAgStatusServico);
        Assert.AreEqual(baseUrl + "NFAgRecepcaoEvento/NFAgRecepcaoEvento.asmx", urls.NFAgRecepcaoEvento);
        Assert.AreEqual("https://dfe-portal.svrs.rs.gov.br/nfag/qrCode", urls.QrCode);
    }

    [TestMethod("Dado o ambiente, quando obtidas as URLs, então não há contrato SOAP próprio e valem os nomes padrão da SVRS")]
    [DataRow(TipoAmbiente.Producao)]
    [DataRow(TipoAmbiente.Homologacao)]
    public void DadoAmbienteQuandoObtidasUrlsEntaoContratosPadrao(TipoAmbiente ambiente)
    {
        // Arrange / Act
        var urls = EnderecadorNFAg.ObterUrls(AutorizadorNFAg.SVRS, ambiente);

        // Assert
        Assert.IsNull(urls.ContratoRecepcao);
        Assert.IsNull(urls.ContratoConsulta);
        Assert.IsNull(urls.ContratoStatusServico);
        Assert.IsNull(urls.ContratoRecepcaoEvento);
    }

    [TestMethod("Dada uma UF, quando obtidas as URLs pela UF, então são as mesmas do autorizador SVRS")]
    [DataRow(Estado.SP)]
    [DataRow(Estado.RS)]
    [DataRow(Estado.MG)]
    [DataRow(Estado.PR)]
    [DataRow(Estado.SC)]
    public void DadaUfQuandoObtidasUrlsPelaUfEntaoIguaisAsDaSvrs(Estado uf)
    {
        foreach (var ambiente in new[] { TipoAmbiente.Producao, TipoAmbiente.Homologacao })
        {
            // Arrange
            var esperado = EnderecadorNFAg.ObterUrls(AutorizadorNFAg.SVRS, ambiente);

            // Act
            var urls = EnderecadorNFAg.ObterUrls(uf, ambiente);

            // Assert
            Assert.AreEqual(AutorizadorNFAg.SVRS, urls.Autorizador);
            Assert.AreEqual(esperado.NFAgRecepcao, urls.NFAgRecepcao);
            Assert.AreEqual(esperado.NFAgConsulta, urls.NFAgConsulta);
            Assert.AreEqual(esperado.NFAgStatusServico, urls.NFAgStatusServico);
            Assert.AreEqual(esperado.NFAgRecepcaoEvento, urls.NFAgRecepcaoEvento);
            Assert.AreEqual(esperado.QrCode, urls.QrCode);
        }
    }

    [TestMethod("Dados os ambientes de produção e homologação, quando obtidas as URLs, então os hosts diferem e o QR Code é o mesmo")]
    public void DadosAmbientesQuandoObtidasUrlsEntaoHostsDiferem()
    {
        // Arrange / Act
        var producao = EnderecadorNFAg.ObterUrls(AutorizadorNFAg.SVRS, TipoAmbiente.Producao);
        var homologacao = EnderecadorNFAg.ObterUrls(AutorizadorNFAg.SVRS, TipoAmbiente.Homologacao);

        // Assert
        Assert.AreNotEqual(new Uri(producao.NFAgRecepcao).Host, new Uri(homologacao.NFAgRecepcao).Host);
        Assert.IsTrue(producao.NFAgRecepcao.StartsWith("https://", StringComparison.Ordinal));
        Assert.IsTrue(homologacao.NFAgRecepcao.StartsWith("https://", StringComparison.Ordinal));
        Assert.AreEqual(producao.QrCode, homologacao.QrCode);
    }

    [TestMethod("Dado um autorizador desconhecido, quando obtidas as URLs, então lança ArgumentOutOfRangeException")]
    public void DadoAutorizadorDesconhecidoQuandoObtidasUrlsEntaoLancaExcecao()
    {
        // Arrange
        var autorizador = (AutorizadorNFAg)99;

        // Act / Assert
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => EnderecadorNFAg.ObterUrls(autorizador, TipoAmbiente.Producao));
    }
}
