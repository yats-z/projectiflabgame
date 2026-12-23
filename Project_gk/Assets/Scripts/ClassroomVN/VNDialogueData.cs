using System;
using UnityEngine;

namespace ClassroomVN
{
    public enum VNCharacterAnimState
    {
        Idle = 0,
        Wave = 1,
        Talking = 2,
        Happy = 3
    }

    [Serializable]
    public class VNDialogueChoice
    {
        public string choiceText = "Lanjut";
        [Tooltip("Index node berikutnya (-1 untuk mengakhiri percakapan)")]
        public int nextNodeIndex = -1;
    }

    [Serializable]
    public class VNDialogueNode
    {
        [TextArea(2, 5)]
        public string lineText = "Halo!";

        [Tooltip("Animasi karakter yang diputar saat baris dialog ini tampil")]
        public VNCharacterAnimState animationState = VNCharacterAnimState.Talking;

        [Tooltip("Jika kosong, menekan F/Spasi/Klik akan lanjut ke nextNodeIndex")]
        public VNDialogueChoice[] choices = Array.Empty<VNDialogueChoice>();

        [Tooltip("Dipakai jika choices kosong (-1 untuk menutup dialog)")]
        public int nextNodeIndex = -1;
    }
}
