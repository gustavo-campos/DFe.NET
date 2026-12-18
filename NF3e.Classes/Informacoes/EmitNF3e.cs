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

namespace NF3e.Classes.Informacoes
{
    /// <summary>#19 - emit - Identificação do emitente da NF3e.</summary>
    [Serializable]
    public class EmitNF3e
    {
        /// <summary>#20 - CNPJ - CNPJ do emitente (informar os zeros não significativos)</summary>
        [XmlElement("CNPJ")]
        public string CNPJ { get; set; }

        /// <summary>#21 - IE - Inscrição Estadual do emitente</summary>
        [XmlElement("IE")]
        public string IE { get; set; }

        /// <summary>#22 - xNome - Razão social ou Nome do emitente (2-60)</summary>
        [XmlElement("xNome")]
        public string xNome { get; set; }

        /// <summary>#23 - xFant - Nome fantasia do emitente (opcional)</summary>
        [XmlElement("xFant")]
        public string xFant { get; set; }

        /// <summary>#24 - enderEmit - Endereço do emitente (TEndeEmi) (ver <see cref="EnderecoNF3e"/>)</summary>
        [XmlElement("enderEmit")]
        public EnderecoNF3e enderEmit { get; set; }

        /// <summary>ISUFEmit - Inscrição na SUFRAMA do emitente (8-9; opcional; NT 2026.002 v1.01, seção 5)</summary>
        [XmlElement("ISUFEmit")]
        public string ISUFEmit { get; set; }
    }
}
