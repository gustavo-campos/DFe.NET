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
using NFe.Classes.Informacoes.Detalhe.Tributacao.Compartilhado.InformacoesIbsCbs.Monofasia;

namespace NFe.Classes.Informacoes.Detalhe.Tributacao.Compartilhado.InformacoesIbsCbs
{
    /// <summary>
    ///     Grupo de Informações do IBS e CBS em operações com imposto monofásico (CST 620)
    ///     <para>
    ///         A partir do PL_010h o grupo foi reestruturado: IBS e CBS passam a ter grupos próprios, cada um
    ///         na modalidade ad rem OU ad valorem (gIBSMonoAdRem/gIBSMonoAdValorem e gCBSMonoAdRem/gCBSMonoAdValorem),
    ///         e o gMonoDif deixou de existir.
    ///     </para>
    ///     <para>
    ///         As propriedades gMonoPadrao, gMonoReten, gMonoRet e gMonoDif deste nível pertencem ao leiaute anterior
    ///         e foram mantidas apenas para leitura de XMLs já autorizados. Não as preencha em novas emissões:
    ///         o XSD do PL_010h rejeita esses grupos.
    ///     </para>
    /// </summary>
    public class gIBSCBSMono
    {
        private decimal _vTotIbsMonoItem;
        private decimal _vTotCbsMonoItem;
        private gIBSMonoAdRem _ibsAdRem;
        private gIBSMonoAdValorem _ibsAdValorem;
        private gCBSMonoAdRem _cbsAdRem;
        private gCBSMonoAdValorem _cbsAdValorem;

        /// <summary>
        ///     UB84a - Grupo de informações da Tributação Monofásica Padrão
        ///     <para>Leiaute anterior ao PL_010h (somente leitura de XMLs antigos).</para>
        /// </summary>
        public gMonoPadrao gMonoPadrao { get; set; }

        /// <summary>
        ///     UB90 - Grupo de informações da Tributação Monofásica Sujeita à Retenção
        ///     <para>Leiaute anterior ao PL_010h (somente leitura de XMLs antigos).</para>
        /// </summary>
        public gMonoReten gMonoReten { get; set; }

        /// <summary>
        ///     UB94 - Grupo de informações da Tributação Monofásica Retida Anteriormente
        ///     <para>Leiaute anterior ao PL_010h (somente leitura de XMLs antigos).</para>
        /// </summary>
        public gMonoRet gMonoRet { get; set; }

        /// <summary>
        ///     UB99 - Grupo de informações do Diferimento da Tributação Monofásica
        ///     <para>Leiaute anterior ao PL_010h (somente leitura de XMLs antigos). Removido no PL_010h.</para>
        /// </summary>
        public gMonoDif gMonoDif { get; set; }

        /// <summary>
        ///     Grupo de informações da Tributação Monofásica Ad Rem do IBS (PL_010h)
        ///     <para>Mutuamente exclusivo com gIBSMonoAdValorem: informar os dois lança <see cref="InvalidOperationException"/>.</para>
        /// </summary>
        public gIBSMonoAdRem gIBSMonoAdRem
        {
            get => _ibsAdRem;
            set => _ibsAdRem = ValidarEscolha(value, _ibsAdValorem, "IBS");
        }

        /// <summary>
        ///     Grupo de informações da Tributação Monofásica Ad Valorem do IBS (PL_010h)
        ///     <para>Mutuamente exclusivo com gIBSMonoAdRem: informar os dois lança <see cref="InvalidOperationException"/>.</para>
        /// </summary>
        public gIBSMonoAdValorem gIBSMonoAdValorem
        {
            get => _ibsAdValorem;
            set => _ibsAdValorem = ValidarEscolha(value, _ibsAdRem, "IBS");
        }

        /// <summary>
        ///     Grupo de informações da Tributação Monofásica Ad Rem da CBS (PL_010h)
        ///     <para>Mutuamente exclusivo com gCBSMonoAdValorem: informar os dois lança <see cref="InvalidOperationException"/>.</para>
        /// </summary>
        public gCBSMonoAdRem gCBSMonoAdRem
        {
            get => _cbsAdRem;
            set => _cbsAdRem = ValidarEscolha(value, _cbsAdValorem, "CBS");
        }

        /// <summary>
        ///     Grupo de informações da Tributação Monofásica Ad Valorem da CBS (PL_010h)
        ///     <para>Mutuamente exclusivo com gCBSMonoAdRem: informar os dois lança <see cref="InvalidOperationException"/>.</para>
        /// </summary>
        public gCBSMonoAdValorem gCBSMonoAdValorem
        {
            get => _cbsAdValorem;
            set => _cbsAdValorem = ValidarEscolha(value, _cbsAdRem, "CBS");
        }

        /// <summary>
        ///     O TMonofasia do PL_010h admite uma modalidade por tributo (ad rem OU ad valorem). Recusa a segunda,
        ///     preservando o grupo já informado (vindo do upstream ZeusAutomacao/DFe.NET, commit 55204af7).
        /// </summary>
        private static T ValidarEscolha<T>(T valor, object outraModalidade, string tributo) where T : class
        {
            if (valor != null && outraModalidade != null)
                throw new InvalidOperationException($"Informe apenas uma modalidade monofásica para {tributo}: ad rem ou ad valorem.");
            return valor;
        }

        /// <summary>
        ///     UB104 - Total de IBS Monofásico
        /// </summary>
        public decimal vTotIBSMonoItem
        {
            get => _vTotIbsMonoItem.Arredondar(2);
            set => _vTotIbsMonoItem = value.Arredondar(2);
        }
        
        /// <summary>
        ///     UB105 - Total da CBS Monofásica
        /// </summary>
        public decimal vTotCBSMonoItem
        {
            get => _vTotCbsMonoItem.Arredondar(2);
            set => _vTotCbsMonoItem = value.Arredondar(2);
        }
    }
}