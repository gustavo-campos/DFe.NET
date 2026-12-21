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
using NFAg.Classes.Flags;

namespace NFAg.Classes.Informacoes
{
    /// <summary>#93 - gMedicao - Grupo que relaciona o item à medição (gMed) e à medida (MOC Anexo I 1.00l, §3).</summary>
    /// <remarks>O XSD define a choice gMedida | tpMotNaoLeitura: informe somente um dos dois.</remarks>
    [Serializable]
    public class GMedicaoNFAg
    {
        /// <summary>#94 - nMed - Referência à medição (gMed/@nMed) a que se refere o item (01 a 99)</summary>
        [XmlElement("nMed")]
        public string nMed { get; set; }

        /// <summary>#95 - gMedida - Grupo de medida (TMedidaAG; choice com tpMotNaoLeitura) (ver <see cref="GMedidaNFAg"/>)</summary>
        [XmlElement("gMedida")]
        public GMedidaNFAg gMedida { get; set; }

        /// <summary>#104 - tpMotNaoLeitura - Motivo da não leitura: 1 - Consumidor; 2 - Distribuidora; 3 - Independente (choice com gMedida)</summary>
        [XmlElement("tpMotNaoLeitura")]
        public MotivoNaoLeituraNFAg? tpMotNaoLeitura { get; set; }

        /// <summary>Indica ao XmlSerializer se <see cref="tpMotNaoLeitura"/> deve ser serializado.</summary>
        public bool tpMotNaoLeituraSpecified { get { return tpMotNaoLeitura.HasValue; } }
    }
}
