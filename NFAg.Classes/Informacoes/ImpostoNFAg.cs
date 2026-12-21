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
using System.Xml.Serialization;
using NFAg.Classes.Tributacao;

namespace NFAg.Classes.Informacoes
{
    /// <summary>imposto - Tributos incidentes no produto ou serviço (MOC Anexo I 1.00l, §3).</summary>
    [Serializable]
    public class ImpostoNFAg
    {
        /// <summary>IBSCBS - Grupo de informações do IBS e da CBS (TTribNFAg; obrigatório no XSD da NFAg) (ver <see cref="TribNFAg"/>)</summary>
        [XmlElement("IBSCBS")]
        public TribNFAg IBSCBS { get; set; }

        /// <summary>PIS - Dados do PIS (opcional) (ver <see cref="PISNFAg"/>)</summary>
        [XmlElement("PIS")]
        public PISNFAg PIS { get; set; }

        /// <summary>COFINS - Dados da COFINS (opcional) (ver <see cref="COFINSNFAg"/>)</summary>
        [XmlElement("COFINS")]
        public COFINSNFAg COFINS { get; set; }

        /// <summary>retTrib - Grupo de informações de retenção de tributos federais (opcional) (ver <see cref="RetTribNFAg"/>)</summary>
        [XmlElement("retTrib")]
        public RetTribNFAg retTrib { get; set; }

        /// <summary>#200 - TFS - Taxa de Fiscalização de Serviço (opcional) (ver <see cref="TFSNFAg"/>)</summary>
        [XmlElement("TFS")]
        public TFSNFAg TFS { get; set; }

        /// <summary>TFU - Taxa de Fiscalização de Uso (opcional) (ver <see cref="TFUNFAg"/>)</summary>
        [XmlElement("TFU")]
        public TFUNFAg TFU { get; set; }
    }
}
