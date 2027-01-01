using System;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.View;

namespace DanceLab.Player
{
    /// <summary>
    /// Сцена призраков 3D (S18): мир поворачивается вокруг вертикали на -CameraYawRad матрицей 3x3, затем камера
    /// на D метров на высоте центра сцены с перспективным делением f = D / (D + pz''); графический движок не используется.
    /// Эталон-призрак фиксированным полупрозрачным цветом и призрак пользователя с краской кости по отклонению
    /// (мёртвая зона ScoringParams не красит, дальше плавно к насыщению). Тело капсулами-конусами одним проходом
    /// OnRender (S43), радиус конца умножается на f (глубина). Пол и сетка — линии пола 4x4 м в той же проекции.
    /// Разметка переда/зада (S20, E7): капсула рисуется тремя слоями — тонкий нейтральный ободок базы, поверх
    /// переднее и заднее ядро, смещённые в 3D по forward торса до проекции (в профиль слои сходятся на ребро);
    /// эталон — непрозрачные янтарь/графит, пользователь — 0.75 поверх краски отклонений; торс — те же передняя
    /// и задняя панели; на голове бейсболка с козырьком вперёд, под призраком стрелка направления на полу.
    /// Кадр сцены с камерой, проекцией и измерениями пикселей вынесен в GhostSceneView, чистые помощники
    /// отрисовки — в GhostGeometry (T111f8ea2); построение пола, подписей и фигуры призрака —
    /// GhostFloorPainter, GhostLabelPainter и GhostFigurePainter (T111f8ea3): OnRender зовёт их
    /// с явными параметрами состояния холста, публичная и internal поверхность прежние.
    /// </summary>
    internal sealed class GhostCanvas : FrameworkElement, IGhostCanvasView
    {
        private static readonly Brush Background = Freeze(new SolidColorBrush(Color.FromRgb(0x14, 0x15, 0x19)));

        /// <summary>Высота центра сцены: камера смотрит на эту высоту, м (источник — GhostSceneView, T111f8ea2).</summary>
        private const double SceneCenterYm = GhostSceneView.SceneCenterYm;

        private double cameraYawRad;

        /// <summary>
        /// Кадр сцены с камерой, проекцией и измерениями пикселей (T111f8ea2): состояние ведёт GhostSceneView;
        /// холст держит зеркало кадра и флага кадра для OnRender.
        /// </summary>
        private readonly GhostSceneView scene = new GhostSceneView();

        /// <summary>Азимут камеры сцены (S18): радиан относительно фронта сцены; 0 — фронтальный вид (c05).</summary>
        public double CameraYawRad
        {
            get => cameraYawRad;
            set
            {
                cameraYawRad = value;
                scene.CameraYawRad = value;
                InvalidateVisual();
            }
        }

        /// <summary>Подписи отладки сцены («пол» и заголовок панели, S41): в игровом оформлении ложь (S52).</summary>
        public bool ShowLabels { get; set; } = true;

        /// <summary>Рисовать ли пол и сетку: миниатюры поз рисуют только фигуру (specs/player/pre-game.md, S65, T69).</summary>
        public bool ShowFloor { get; set; } = true;

        /// <summary>Стрелка направления под призраком (S20): миниатюры и сцена входа рисуют без неё.</summary>
        public bool ShowDirectionArrow { get; set; } = true;

        /// <summary>
        /// Текущий масштаб сцены, пикселей на метр (зоны игрового экрана вдвоём,
        /// duel S5, T107e): тот же кадр сцены, что ведёт рендер; кадра нет —
        /// запасной широкий вид, как в OnRender.
        /// </summary>
        public double ScalePxPerM => scene.EffectiveScale(ActualHeight / 3.2);

        /// <summary>Текущая линия пола сцены, пикселей от верха холста (зоны, duel S5, T107e).</summary>
        public double FloorScreenY => sceneFrame.FloorScreenY;

        /// <summary>Непрозрачность призрака эталона (зоны рисуют бледный эталон, duel S5, T107e): 1 — как в одиночной игре.</summary>
        public double ReferenceOpacity { get; set; } = 1.0;

        /// <summary>
        /// Фигура игрока у корня эталона (S123, правка 19.12.2026, пакет T110): при включённом переключателе
        /// корень фигуры игрока = корень эталона плюс перемещение игрока от якоря (первый показанный кадр
        /// после <see cref="ResetFrame"/>), поэтому фигура стоит там же, где эталон, и того же экранного
        /// размера; высота корня своя. По умолчанию выключен: холсты ведут себя как прежде.
        /// </summary>
        public bool UserAtReferenceRoot { get; set; }

        /// <summary>
        /// Перерыв в трекинге игрока, после которого якорь ставится заново (S123, T110j): игрок может
        /// отойти от сенсора и вернуться в другое место, и без сброса фигура стояла бы в стороне от
        /// эталона; краткие пропадания трекинга (короче этого времени) якорь не трогают.
        /// </summary>
        public double UserAnchorResetSec
        {
            get => userAnchor.ResetSec;
            set => userAnchor.ResetSec = value;
        }

        /// <summary>Сдвиг головы призрака-эталона вбок, метры (specs/player/gesture-menu.md, S81, T78): показ кивка и покачивания наставником.</summary>
        public double HeadShiftXM
        {
            get => headShiftXM;
            set
            {
                headShiftXM = value;
                InvalidateVisual();
            }
        }

        /// <summary>Сдвиг головы призрака-эталона вверх, метры (S81, T78).</summary>
        public double HeadShiftYM
        {
            get => headShiftYM;
            set
            {
                headShiftYM = value;
                InvalidateVisual();
            }
        }

        private double headShiftXM, headShiftYM;

        private CanonicalFrame? reference;
        private CanonicalFrame? user;
        private double[]? userDeviation;
        private GhostLengths lengths = GhostLengths.FromLeg(0.8);

        /// <summary>Якорь и перерывы трекинга игрока (S123, T110j): логика ведётся GhostUserAnchor (T111f8ea1).</summary>
        private readonly GhostUserAnchor userAnchor = new GhostUserAnchor();

        /// <summary>Часы для перерыва якоря (T110j, T112s-a9): тесты подставляют свои; в игре — часы окна.</summary>
        internal IClock AnchorClock
        {
            get => userAnchor.Clock;
            set => userAnchor.Clock = value;
        }

        /// <summary>Якорь фигуры игрока для безоконных тестов (T110j): какой кадр стал якорем.</summary>
        internal CanonicalFrame? UserAnchor => userAnchor.Anchor;

        /// <summary>Последний кадр сцены от SceneFollower (S26): хранится в GhostSceneView (T111f8ea2).</summary>
        private SceneFollower.Frame sceneFrame => scene.Frame;

        /// <summary>Кадр сцены ведётся SceneFollower (рамка видео пришла хотя бы раз).</summary>
        private bool framed => scene.Framed;

        /// <summary>Поправка высоты корня эталона, доли длины ноги (S32).</summary>
        private double groundShiftU;

        public GhostCanvas()
        {
            ClipToBounds = true;
        }

        /// <summary>Длины костей для прямой кинематики обоих призраков (игра: одинаковые до калибровки).</summary>
        public void SetLengths(GhostLengths newLengths)
        {
            lengths = newLengths;
        }

        public void SetReference(CanonicalFrame frame)
        {
            reference = frame;
        }

        /// <summary>Поза пользователя и отклонения костей в радианах (null — пользователя нет).</summary>
        public void SetUser(CanonicalFrame? frame, double[]? deviationRad)
        {
            user = frame;
            userDeviation = deviationRad;
            if (frame != null)
            {
                userAnchor.Observe(frame); // якорь (S123, T110j): правило перенесено в GhostUserAnchor (T111f8ea1)
            }
            // frame == null: якорь и lastUserUtc не меняются (T110j) — краткое пропадание трекинга якорь не трогает

            InvalidateVisual();
        }

        /// <summary>
        /// Кадр сцены из рамки танцора (S26, S44, S45): hasBox — есть ли рамка (ScreenBox.IsValid);
        /// topPx/bottomPx/leftPx/rightPx — рамка танцора, feetYPx — линия обуви (S32), rootXpx —
        /// экранная X корня танцора текущего кадра (S45), все пиксели уже в системе панели сцены
        /// (пересчёт из панели видео делает окно); curTopPx/curBottomPx/curFeetYPx/curLeftPx/curRightPx —
        /// рамка кадра, ближайшего к текущему моменту (S47), NaN, если кадра нет;
        /// panelW, panelH — размер панели сцены; sliderZoom —
        /// множитель слайдера «Кадр» (нужен только запасному широкому виду). Габарит позы эталона в
        /// метрах считает GhostSceneView.SetFrame (T111f8ea2; тот же габарит, что <see cref="ReferencePoseSize"/>)
        /// и идёт в SceneFollower вместе с ростом призрака. Призрак получает тот же размер на экране,
        /// что танцор (с допуском S44), стоит в точке корня танцора (S45), камера следует за корнем эталона.
        /// </summary>
        public void SetFrame(bool hasBox, double topPx, double bottomPx, double leftPx, double rightPx,
                double feetYPx, double rootXpx, double curTopPx, double curBottomPx, double curFeetYPx,
                double curLeftPx, double curRightPx, double panelW, double panelH, double sliderZoom)
        {
            scene.SetFrame(hasBox, topPx, bottomPx, leftPx, rightPx, feetYPx, rootXpx,
                    curTopPx, curBottomPx, curFeetYPx, curLeftPx, curRightPx,
                    panelW, panelH, sliderZoom, reference, lengths, groundShiftU, headShiftXM, headShiftYM);
            InvalidateVisual();
        }

        /// <summary>
        /// Статичный вид для миниатюр (specs/player/pre-game.md, S65, T69):
        /// масштаб, линия пола и экранная ось корня заданы напрямую, цель камеры —
        /// корень позы эталона (фигура не смещается вбок, когда корень не в центре сцены);
        /// SceneFollower не вызывается, рендер идёт по этому кадру.
        /// </summary>
        public void SetStaticView(double scalePxPerM, double floorScreenY, double centerScreenX)
        {
            var root = reference != null ? RootOf(reference, lengths) : default;
            scene.SetStaticView(scalePxPerM, floorScreenY, centerScreenX, root.X, root.Z);
            InvalidateVisual();
        }

        /// <summary>
        /// Высота позы эталона в метрах (specs/player/pre-game.md, S65, T69): тот же габарит,
        /// что считает <see cref="ReferencePoseSize"/> (с капсулами, куполом и козырьком). Эталона нет — 0.
        /// </summary>
        public double ReferencePoseHeightM()
        {
            ReferencePoseSize(out _, out var heightM);
            return heightM;
        }

        /// <summary>
        /// Ширина позы эталона в метрах (specs/player/pre-game.md, S65, T69b): тот же габарит
        /// вдоль экранной горизонтали камеры, что считает <see cref="ReferencePoseSize"/>. Эталона нет — 0.
        /// </summary>
        public double ReferencePoseWidthM()
        {
            ReferencePoseSize(out var widthM, out _);
            return widthM;
        }

        /// <summary>
        /// Габарит позы эталона в метрах (S44): по суставам решённой позы
        /// Solve(reference, lengths, −groundShiftU) с радиусами капсул, куполом бейсболки и козырьком.
        /// Высота — от пола сцены (y = 0) до верхней точки; меньше 0.3 — рост призрака. Ширина — вдоль
        /// экранной горизонтали камеры сцены H = (cos θ, 0, −sin θ), θ = yaw + фронт сцены; меньше
        /// 0.05 — 0.05. Эталона нет — 0 и 0.
        /// </summary>
        private void ReferencePoseSize(out double widthM, out double heightM)
        {
            GhostPoseSolver.PoseSize(reference, lengths, groundShiftU, headShiftXM, headShiftYM, cameraYawRad, out widthM, out heightM);
        }

        /// <summary>Задать поправку высоты корня эталона (S32), доли длины ноги.</summary>
        public void SetGroundShift(double legUnits)
        {
            groundShiftU = legUnits;
            InvalidateVisual();
        }

        /// <summary>Сброс кадра сцены для нового прогона сглаживания: тур (S34) пересоздаёт следящий кадр и прокручивает сглаживание заново.</summary>
        public void ResetFrame()
        {
            scene.Reset();
            userAnchor.Reset(); // якорь (S123, T110j): следующий непустой кадр задаёт якорь заново, отсчёт перерыва с нуля
        }

        /// <summary>
        /// Габарит эталон-призрака в пикселях панели сцены по той же проекции, что OnRender (S34, tour.tsv ghost*):
        /// голова с куполом бейсболки (радиус 1.06) и козырьком, концы костей, расширенные на радиусы
        /// конусов в суставах (S43). Расчёт ведёт GhostSceneView.BoundsOf (T111f8ea2). Эталона нет — Rect.Empty.
        /// </summary>
        public Rect ReferenceBounds() => reference == null ? Rect.Empty
                : scene.BoundsOf(reference, lengths, -groundShiftU, headShiftXM, headShiftYM, ActualHeight / 3.2);

        /// <summary>
        /// Габарит нарисованной фигуры игрока в пикселях панели сцены (S123, T110f) — той же проекции,
        /// что ReferenceBounds: кадр после подстановки корня (<see cref="DrawnUserFrame"/>), сдвиг корня 0,
        /// сдвигов головы нет. Расчёт ведёт GhostSceneView.BoundsOf (T111f8ea2). Пользователя нет — null.
        /// </summary>
        internal Rect? UserBounds() => DrawnUserFrame() is CanonicalFrame f
                ? scene.BoundsOf(f, lengths, 0.0, 0.0, 0.0, ActualHeight / 3.2)
                : (Rect?)null;

        /// <summary>
        /// Экранная X-координата проекции корня эталон-призрака для отчёта тура (S34, tour.tsv ghostRootDx):
        /// точка мира (Root.X, Root.Y, Root.Z) из Solve(reference, lengths, −groundShiftU) той же проекцией,
        /// что ReferenceBounds (те же масштаб, центр и цель камеры; расчёт в GhostSceneView, T111f8ea2).
        /// Эталона нет — NaN.
        /// </summary>
        public double ReferenceRootX() =>
                scene.ReferenceRootPoint(reference, lengths, groundShiftU, headShiftXM, headShiftYM, ActualHeight / 3.2)?.X ?? double.NaN;

        /// <summary>
        /// Экранная Y-координата проекции корня эталон-призрака для отчёта тура (S34): та же точка мира
        /// и та же проекция, что ReferenceRootX. Эталона нет — NaN.
        /// </summary>
        public double ReferenceRootY() =>
                scene.ReferenceRootPoint(reference, lengths, groundShiftU, headShiftXM, headShiftYM, ActualHeight / 3.2)?.Y ?? double.NaN;

        /// <summary>
        /// Насколько стопы прямой кинематики эталона висят над полом (S32), доли длины ноги: для каждого кадра трека
        /// берётся низ нижней стопы (лодыжка минус радиус капсулы голени 0.12 * Shin) при единичной длине ноги,
        /// результат — 10-й перцентиль по треку (самые нижние кадры: танцор стоит на полу). Отрицательное значение
        /// означает, что стопы уходят под пол. 0, если в треке нет кадров с валидными ногами.
        /// </summary>
        public static double ComputeGroundShift(CanonicalTrack track) => GhostPoseSolver.ComputeGroundShift(track);

        /// <summary>Y точки (x, y) холста в системе холста отсчёта (IGhostCanvasView, T112s-c7):
        /// тот же TranslatePoint.Y; холст отсчёта приходит за интерфейсом, элемент вида — реализация.</summary>
        double IGhostCanvasView.TranslatePointY(double x, double y, IGhostCanvasView relativeTo)
        {
            return TranslatePoint(new Point(x, y), (UIElement)relativeTo).Y;
        }

        protected override void OnRender(DrawingContext dc)
        {
            var w = ActualWidth;
            var h = ActualHeight;

            // до первого тика с рамкой (S26) запасной широкий вид тоже ведёт SceneFollower:
            // рендер всегда идёт по одним формулам кадра
            if (!framed)
            {
                SetFrame(false, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, w, h, 1.0);
            }

            // цель камеры (S26): следование за корнем эталона из SceneFollower
            UpdateCameraTarget();

            dc.DrawRectangle(Background, null, new Rect(0, 0, w, h));
            if (w < 50 || h < 50)
            {
                return;
            }

            // масштаб и центр от SceneFollower (S26): рамка танцора на видео, до неё — запасной
            // широкий вид; точка (targetXm, 0, targetZm) проецируется в (cx, FloorScreenY)
            var scale = sceneFrame.ScalePxPerM;
            if (double.IsNaN(scale) || double.IsInfinity(scale) || scale <= 0)
            {
                scale = h / 3.2;
            }

            var cx = sceneFrame.CenterScreenX;
            var cy = sceneFrame.FloorScreenY - (SceneCenterYm * scale);

            if (ShowFloor)
            {
                GhostFloorPainter.DrawFloor(dc, w, h, cx, cy, scale, cameraYawRad, scene.TargetXm, scene.TargetZm, scene);
            }
            if (reference != null)
            {
                GhostFigurePainter.DrawGhost(dc, reference, GhostSkin.ReferenceColor, GhostSkin.ReferenceSkin, null, ReferenceOpacity, cx, cy, scale, -groundShiftU, lengths, scene, ShowDirectionArrow, headShiftXM, headShiftYM);
            }

            var drawnUser = DrawnUserFrame();
            if (drawnUser != null)
            {
                GhostFigurePainter.DrawGhost(dc, drawnUser, GhostSkin.UserBaseColor, GhostSkin.UserSkin, userDeviation, 0.85, cx, cy, scale, 0.0, lengths, scene, ShowDirectionArrow);
            }

            // подписи на подложках поверх призраков (S41): призрак проходит под ними
            GhostLabelPainter.DrawLabels(dc, w, cx, cy, scale, ShowLabels, cameraYawRad, scene.TargetXm, scene.TargetZm, VisualTreeHelper.GetDpi(this).PixelsPerDip, scene);
        }

        /// <summary>Цель камеры сцены из последнего кадра SceneFollower (S26) — общая для OnRender и ReferenceBounds: расчёт в GhostSceneView (T111f8ea2); пол и подписи получают цель параметрами (T111f8ea3).</summary>
        private void UpdateCameraTarget() => scene.UpdateCameraTarget();

        /// <summary>Горизонтальный корень позы в мире: heading-фрейм на RootForward/RootSide (высота добавляется отдельно в Solve).
        /// Делегат GhostPoseSolver.RootOf. Снаружи после T112s-c7 не зовёт никто (рендерер зон — GhostPoseSolver.RootOf
        /// напрямую); единственный вызов — SetStaticView этого холста: корень эталона в статичном виде зоны (duel, T107f).</summary>
        internal static GhostVec RootOf(CanonicalFrame f, GhostLengths len) => GhostPoseSolver.RootOf(f, len);

        /// <summary>
        /// Корень фигуры игрока для рисования (S123, T110f): корень эталона плюс перемещение игрока от
        /// якоря — первого показанного кадра после ResetFrame. Чистая функция без состояния, проверяется числами.
        /// </summary>
        internal static (double RootForward, double RootSide) DisplayRoot(CanonicalFrame user, CanonicalFrame reference, CanonicalFrame anchor) => GhostUserAnchor.DisplayRoot(user, reference, anchor);

        /// <summary>
        /// Кадр игрока для рисования (S123, T110f): при включённом <see cref="UserAtReferenceRoot"/>, когда
        /// есть якорь и эталон, — копия кадра игрока с корнем из <see cref="DisplayRoot"/> (высота корня
        /// RootHeight остаётся своей); иначе кадр как прежде. Пользователя нет — null.
        /// </summary>
        private CanonicalFrame? DrawnUserFrame() => GhostUserAnchor.DrawnFrame(user, reference, userAnchor.Anchor, UserAtReferenceRoot);

        private static T Freeze<T>(T freezable)
            where T : Freezable
        {
            freezable.Freeze();
            return freezable;
        }
    }
}
