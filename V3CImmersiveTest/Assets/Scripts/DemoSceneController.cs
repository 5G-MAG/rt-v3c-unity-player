/*
* Copyright (c) 2025 InterDigital CE Patent Holdings SASU
* Licensed under the License terms of 5GMAG software (the "License").
* You may not use this file except in compliance with the License.
* You may obtain a copy of the License at https://www.5g-mag.com/license .
* Unless required by applicable law or agreed to in writing, software distributed under the License is
* distributed on an "AS IS" BASIS,
* WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
* See the License for the specific language governing permissions and limitations under the License.
*/

using UnityEngine;
using static IDCC.V3CDecoder.V3CDecoderManager;

namespace IDCC.V3CDecoder.Demo
{
    public class DemoSceneController : MonoBehaviour
    {
        public V3CDecoderManager m_v3cDecoder;

        public GameObject errorUI;

        //private bool m_isStarted = false;
        private int m_mediaIndex = 0;

        public int MediaIndex => m_mediaIndex;

        private bool m_isPaused = false;

        private uint m_errorLevel = 0;
        private uint m_errorId = 0;

        private void Start()
        {
            m_v3cDecoder.onErrorEvent += OnErrorEvent;
            m_mediaIndex = m_v3cDecoder.m_startMediaId;
        }

        public void OnErrorEvent(uint errorLevel, uint errorId)
        {
            m_errorLevel = errorLevel;
            m_errorId = errorId;
        }

        private void Update()
        {
            if (m_errorId != 0 && V3CPlayerHud.Instance != null)
            {
                // the HUD shows errors itself
                m_errorLevel = 0;
                m_errorId = 0;
            }
            else if (m_errorId != 0)
            {
                ErrorManager errorManager = errorUI.GetComponent<ErrorManager>();
                errorUI.SetActive(true);
                errorManager.SetError(m_errorLevel, m_errorId);
                errorManager.ShowErrorMenu();
                //if (m_errorLevel > 1)
                //    m_v3cDecoder.Stop();
                m_errorLevel = 0;
                m_errorId = 0;
            }
        }

        public void StartStop()
        {
            if (m_v3cDecoder.m_isStarted)
            {
                m_v3cDecoder.TogglePlayPause();

            }
            else
            {
                m_v3cDecoder.StartPlugin();
            }
        }

        // Plays the given playlist entry; starts the plugin first when it is not running yet.
        public void PlayMedia(int index)
        {
            int num_media = (int)DecoderPluginInterface.GetNumberOfMedia();
            if (index < 0 || index >= num_media)
            {
                return;
            }
            m_mediaIndex = index;
            Debug.Log($"Playing media at index {m_mediaIndex}");
            m_v3cDecoder.ChangeMedia(m_mediaIndex);
        }

        // Starts the plugin again on the given playlist entry. ChangeMedia ignores a request for the media
        // id it holds as current, which is wrong after a failed attempt on another entry: the plugin is
        // still on the failed entry while the manager reports the previous one as current.
        public void RestartMedia(int index)
        {
            int num_media = (int)DecoderPluginInterface.GetNumberOfMedia();
            if (index < 0 || index >= num_media)
            {
                return;
            }
            m_mediaIndex = index;
            Debug.Log($"Restarting on media at index {m_mediaIndex}");
            if (m_v3cDecoder.m_isStarted)
            {
                m_v3cDecoder.Stop();
            }
            m_v3cDecoder.StartPlugin(m_mediaIndex);
        }

        public void LoadNextMedia()
        {
            m_mediaIndex = (m_mediaIndex + 1) % (int)DecoderPluginInterface.GetNumberOfMedia();
            Debug.Log($"Loading next media at index {m_mediaIndex}");
            m_v3cDecoder.ChangeMedia(m_mediaIndex);
        }

        public void LoadPreviousMedia()
        {
            int num_media = (int)DecoderPluginInterface.GetNumberOfMedia();
            m_mediaIndex = (m_mediaIndex - 1 + num_media) % num_media;
            Debug.Log($"Loading previous media at index {m_mediaIndex}");
            m_v3cDecoder.ChangeMedia(m_mediaIndex);
        }

    }
}
