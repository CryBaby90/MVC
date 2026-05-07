using I2.Loc;
using System.Collections;
using TrueSync.Fix64;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using Csp;
using HotFix_Project.Model;

namespace HotFix_Project.UI.View
{
    public partial class UIArcadeGameOverView : UIViewBase {
        public enum EResultType {
            Lose,
            Win,
            Passed,
        }

        public struct ParamData{
            public EResultType result;
            public int chapterId;
            public int levelCnt;
            public int timeLeft;
            public int levelOneScore;
            public int levelTwoScore;
            public int totalScore;
            public int timeAddScore;
            public bool isNewRecord;
            public string finalTip;
            public string overBg;
        }

        public interface IViewEvent : IViewEventBase {
            void OnClick();
        }
        [SerializeField] Image _shareBtnImage;
        [SerializeField] Text _txtTitle;
        [SerializeField] Image _lightTitle;
        [SerializeField] Text _txtTimeLeft;
        [SerializeField] Text _txtScore1;
        [SerializeField] Text _txtScore2;
        [SerializeField] Text _txtTotalScore;
        [SerializeField] Text _txtTip;
        [SerializeField] Text _txtBtn;
        [SerializeField] Image _chapterBgImage;
        [SerializeField] string _exitSpritePath;
        [SerializeField] GameObject _totalScoreRoot;
        [SerializeField] GameObject _newRecord;
        [SerializeField] UIButton _btn;
        [SerializeField] GameObject _btnEffect;
        [SerializeField] Animator _animator;
        [SerializeField] Color _yellowColor;
        [SerializeField] Color _grayColor;
        [SerializeField] Color _loseTitleTextColor;
        [SerializeField] Color _loseTitleLightColor;
        [Header("分享")]
        [SerializeField] MonoShareCmpt _monoShareCmpt;
        ParamData _data;
        int _activityId;
        ActivityModel _activityModel;
        const string _leaveBtnImage = "Assets/Sprites/ui/button_blue.png";
        protected override void OnOpen(UIParam param) {
            base.OnOpen(param);
            if (param is UIParam<ParamData, int> data){
                _data = data.Value1;
                _activityId = data.Value2;
                _activityModel = ActivityDataManager.GetInstance().GetActivity(_activityId);
                _chapterBgImage.SetSprite(_data.overBg);
                _newRecord.SetActive(_data.isNewRecord);
                //SetShareBtn(false);
                SetLevelScore(_txtScore1,_data.levelOneScore, _data.levelCnt == 1);
                SetLevelScore(_txtScore2,_data.levelTwoScore, _data.levelCnt == 2);
                SetLeftTime(_data.timeLeft);
                //SetShareBtn(!(_data.levelCnt == 1 && _data.result == EResultType.Passed));
                if (_data.result == EResultType.Win || _data.result == EResultType.Passed){
                    _txtTitle.SetText(LocalizationManager.GetTranslation("CongratsLevel"));                   
                    if (_data.result == EResultType.Passed){
                        _txtBtn.SetText(LocalizationManager.GetTranslation("ReStartBattle"));
                        _btnEffect.gameObject.SetActive(true);
                        _totalScoreRoot.SetActive(false);
                        _txtTip.SetText(LocalizationManager.GetTranslation("DifficultyUpHint"));
                    }
                    else{
                        ShowFinal();
                    }
                }
                else{
                    _txtTitle.SetText(LocalizationManager.GetTranslation("UIGameOverMain_5"));
                    _txtTitle.color = _loseTitleTextColor;
                    _lightTitle.color = _loseTitleLightColor;
                    ShowFinal();
                }
            }
                
            SetShareComp();
            _animator.Play("Arcade_win");
        }

        public void SetShareComp() {
            if(_data.levelCnt <= 1) {
                _monoShareCmpt?.Init(0, default, false, _activityModel == null ? -1 : _activityModel.TemplateId);
            }
            else {
                _monoShareCmpt?.Init(0, default, true, _activityModel == null ? -1 : _activityModel.TemplateId);
            }

            /*if (_data.result.Equals(EResultType.Win)) {
                _monoShareCmpt?.Init(0, default, true);
            }
            else {
                _monoShareCmpt?.Init(0, default, false);
            }*/
        }

        protected override void OnInit()
        {
            base.OnInit();
            _btn.Setup((_clickEvent as IViewEvent).OnClick);
        }

        void ShowFinal(){
            _txtBtn.SetText(LocalizationManager.GetTranslation("LeaveSimple"));
            var btnImage = _btn.gameObject.GetComponent<Image>();
            if (btnImage != null)
                btnImage.SetSprite(_leaveBtnImage);
            _totalScoreRoot.SetActive(true);
            _txtTotalScore.SetText(_data.totalScore.ToString());
            _txtTip.SetText(_data.finalTip);
        }

        void SetLevelScore(Text scoreText,int score,bool isCurrArea) {
            int addScore = isCurrArea ? _data.timeAddScore : 0;
            if (score > 0) {
                _currScore = score - addScore;
                _targetScore = score;
                _currLeftTime = _data.timeLeft;
                scoreText.SetText(_currScore.ToString());
                scoreText.color = _yellowColor;
                if (addScore > 0) {
                    Invoke(() => {
                        _changeScoreText = scoreText;
                        _eachChangeValue = addScore / _changeCnt;
                        _eachChangeValue = _eachChangeValue == 0 ? 1 : _eachChangeValue;
                        _eachTimeChangeValue = _data.timeLeft / _changeCnt;
                        _eachTimeChangeValue = _eachTimeChangeValue == 0 ? 1 : _eachTimeChangeValue;
                    },2f);
                }                    
            }
            else {
                if (isCurrArea && score == 0) {
                    scoreText.SetText(0.ToString());
                    scoreText.color = _yellowColor;
                    
                }
                else {
                    scoreText.SetText(LocalizationManager.GetTranslation("NotScore"));
                    scoreText.color = _grayColor;
                }
            }
        }

        int _currScore;
        int _targetScore;
        int _currLeftTime;
        int _eachChangeValue;
        int _eachTimeChangeValue;
        const int _changeCnt = 60; //变化帧数
        Text _changeScoreText;
        protected override void OnUpdate(int delta) {
            base.OnUpdate(delta);
            if (_changeScoreText != null) {
                _currScore += _eachChangeValue;
                _currLeftTime -= _eachTimeChangeValue;
                if (_currScore >= _targetScore) {
                    if(_data.result != EResultType.Lose)
                        SetLeftTime(0);
                    _changeScoreText.SetText(_targetScore.ToString());
                    _changeScoreText = null;
                }
                else {
                    _changeScoreText.SetText(_currScore.ToString());
                    SetLeftTime(_currLeftTime);
                }
            }
        }

        void SetShareBtn(bool status) {
            _shareBtnImage.transform.localScale = Vector3.one * (status ? 1 : 0);
            _shareBtnImage.raycastTarget = status;
        }

        void SetLeftTime(int time) {
            _txtTimeLeft.SetText(ExtensionLocalizationString.FormatKey("LeftSeconds", Utility.GameUtility.GetYellowRichText(time.ToString())));
        }

        protected override void OnClose() {
            base.OnClose();
            _btn?.Dispose();
        }
    }
}
