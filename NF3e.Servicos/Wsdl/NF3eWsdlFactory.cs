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
using CTe.CTeOSDocumento.Common;
using NF3e.Classes.Servicos;
using NF3e.Wsdl.Servicos;

namespace NF3e.Servicos.Wsdl
{
    /// <summary>
    /// Cria os clientes SOAP da NF3e. Pode ser substituída nos testes para simular a SEFAZ.
    /// </summary>
    public interface INF3eWsdlFactory
    {
        /// <summary>Cria o cliente de um webservice da NF3e.</summary>
        /// <param name="servico">Serviço.</param>
        /// <param name="configuracao">URL, certificado e timeout.</param>
        /// <param name="contrato">Namespace e soapAction do WSDL do autorizador (<see cref="NF3e.Utils.Enderecos.UrlNF3e"/>); <c>null</c> usa o padrão da SVRS.</param>
        /// <returns>O cliente SOAP.</returns>
        INF3eServicoWsdl Criar(ServicoNF3e servico, WsdlConfiguracao configuracao, ContratoSoapNF3e contrato = null);
    }

    /// <summary>Webservices da NF3e.</summary>
    public enum ServicoNF3e
    {
        /// <summary>NF3eRecepcaoSinc (recepção síncrona).</summary>
        Recepcao,

        /// <summary>NF3eConsulta (consulta da situação).</summary>
        Consulta,

        /// <summary>NF3eStatusServico (status do serviço).</summary>
        StatusServico,

        /// <summary>NF3eRecepcaoEvento (recepção de eventos).</summary>
        RecepcaoEvento
    }

    /// <summary>
    /// Implementação padrão: cria os clientes SOAP reais de <see cref="NF3e.Wsdl.Servicos"/>.
    /// </summary>
    public class NF3eWsdlFactory : INF3eWsdlFactory
    {
        /// <inheritdoc />
        public INF3eServicoWsdl Criar(ServicoNF3e servico, WsdlConfiguracao configuracao, ContratoSoapNF3e contrato = null)
        {
            var nomeServico = contrato != null ? contrato.NomeServico : null;
            var nomeOperacao = contrato != null ? contrato.NomeOperacao : null;
            switch (servico)
            {
                case ServicoNF3e.Recepcao: return new NF3eRecepcaoSinc(configuracao, nomeServico, nomeOperacao);
                case ServicoNF3e.Consulta: return new NF3eConsulta(configuracao, nomeServico, nomeOperacao);
                case ServicoNF3e.StatusServico: return new NF3eStatusServico(configuracao, nomeServico, nomeOperacao);
                default: return new NF3eRecepcaoEvento(configuracao, nomeServico, nomeOperacao);
            }
        }
    }
}
