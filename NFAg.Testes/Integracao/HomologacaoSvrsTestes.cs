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
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;
using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using NFAg.Servicos;
using NFAg.Servicos.Configuracao;
using NFAg.Testes.Comum;

namespace NFAg.Testes.Integracao;

/// <summary>
/// Testes de integração com o ambiente de homologação real da SVRS. Só rodam quando as variáveis de ambiente
/// <c>NFSE_HOMOLOG_CERT_PATH</c> (caminho do PFX) e <c>NFSE_HOMOLOG_CERT_SENHA</c> estão definidas; sem elas o
/// teste fica inconclusivo. O certificado e a senha nunca ficam no código.
/// </summary>
[TestClass]
[TestCategory("Integracao")]
public class HomologacaoSvrsTestes
{
    [TestMethod("Dado o certificado de homologação, quando consultado o status do serviço na SVRS, então a SEFAZ responde retConsStatServNFAg válido no XSD")]
    public async Task DadoCertificadoQuandoConsultadoStatusNaSvrsEntaoRespondeRetornoValido()
    {
        // Arrange
        var caminho = Environment.GetEnvironmentVariable("NFSE_HOMOLOG_CERT_PATH");
        var senha = Environment.GetEnvironmentVariable("NFSE_HOMOLOG_CERT_SENHA");
        if (string.IsNullOrWhiteSpace(caminho) || senha == null)
            Assert.Inconclusive("Defina NFSE_HOMOLOG_CERT_PATH e NFSE_HOMOLOG_CERT_SENHA para rodar o teste contra a homologação da SVRS.");

        using var certificado = new X509Certificate2(caminho!, senha, X509KeyStorageFlags.Exportable);
        var configuracao = new ConfiguracaoServicoNFAg { cUF = Estado.RS, tpAmb = TipoAmbiente.Homologacao, Certificado = certificado, TimeOut = 60000 };
        using var servicos = new ServicosNFAg(configuracao);

        // Act
        var retorno = await servicos.ConsultarStatusServicoAsync();

        // Assert
        Assert.IsNotNull(retorno.Retorno, retorno.RetornoXml);
        Assert.AreEqual(TipoAmbiente.Homologacao, retorno.Retorno.tpAmb);
        Assert.IsTrue(retorno.Retorno.cStat > 0, retorno.RetornoXml);
        Assert.AreEqual(string.Empty, SchemasTeste.ErrosDe(retorno.RetornoXml), retorno.RetornoXml);
    }
}
