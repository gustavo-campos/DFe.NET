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
using NFCom.Wsdl.Servicos;

namespace NFCom.Servicos.Wsdl
{
    /// <summary>
    /// Cria os clientes SOAP da NFCom. Pode ser substituída nos testes para simular a SEFAZ.
    /// </summary>
    public interface INFComWsdlFactory
    {
        /// <summary>Cria o cliente de um webservice da NFCom.</summary>
        /// <param name="servico">Serviço.</param>
        /// <param name="configuracao">URL, certificado e timeout.</param>
        /// <returns>O cliente SOAP.</returns>
        INFComServicoWsdl Criar(ServicoNFCom servico, WsdlConfiguracao configuracao);
    }

    /// <summary>Webservices da NFCom.</summary>
    public enum ServicoNFCom
    {
        /// <summary>NFComRecepcao (recepção síncrona).</summary>
        Recepcao,

        /// <summary>NFComConsulta (consulta da situação).</summary>
        Consulta,

        /// <summary>NFComStatusServico (status do serviço).</summary>
        StatusServico,

        /// <summary>NFComRecepcaoEvento (recepção de eventos).</summary>
        RecepcaoEvento
    }

    /// <summary>
    /// Implementação padrão: cria os clientes SOAP reais de <see cref="NFCom.Wsdl.Servicos"/>.
    /// </summary>
    public class NFComWsdlFactory : INFComWsdlFactory
    {
        /// <inheritdoc />
        public INFComServicoWsdl Criar(ServicoNFCom servico, WsdlConfiguracao configuracao)
        {
            switch (servico)
            {
                case ServicoNFCom.Recepcao: return new NFComRecepcao(configuracao);
                case ServicoNFCom.Consulta: return new NFComConsulta(configuracao);
                case ServicoNFCom.StatusServico: return new NFComStatusServico(configuracao);
                default: return new NFComRecepcaoEvento(configuracao);
            }
        }
    }
}
