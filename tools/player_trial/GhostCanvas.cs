using System;
using System.Windows;
using System.Windows.Media;
using DanceLab.Core.Canonical;
using DanceLab.View;

namespace PlayerTrial
{
    /// <summary>
    /// Сцена призраков 3D (S18): мир поворачивается вокруг вертикали на -CameraYawRad матрицей 3x3, затем камера
    /// на D метров на высоте центра сцены с перспективным делением f = D / (D + pz''); графический движок не используется.
    /// Эталон-призрак фиксированным полупрозрачным цветом и призрак пользователя с краской кости по отклонению
    /// (мёртвая зона TrialParams не красит, дальше плавно к насыщению). Тело капсулами-конусами одним проходом
    /// OnRender (S43), радиус конца умножается на f (глубина). Пол и сетка — линии пола 4x4 м в той же проекции.
    /// Разметка переда/зада (S20, E7): капсула рисуется тремя слоями — тонкий нейтральный ободок базы, поверх
    /// переднее и заднее ядро, смещённые в 3D по forward торса до проекции (в профиль слои сходятся на ребро);
    /// эталон — непрозрачные янтарь/графит, пользователь — 0.75 поверх краски отклонений; торс — те же передняя
    /// и задняя панели; на голове бейсболка с козырьком вперёд, под призраком стрелка направления на полу.
    /// Кадр сцены с камерой, проекцией и измерениями пикселей вынесен в GhostSceneView, чистые помощники
    /// отрисовки — в GhostRenderHelpers (T111f8ea2); холст зовёт их через обёртки с прежними именами.
    /// </summary>
    internal sealed class GhostCanvas : FrameworkElement
    {
        private static readonly Brush Background = Freeze(new SolidColorBrush(Color.FromRgb(0x14, 0x15, 0x19)));
        private static readonly Pen GridPen = Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x2c, 0x2e, 0x36)), 1));
        private static readonly Pen FloorPen = Freeze(new Pen(new SolidColorBrush(Color.FromRgb(0x4c, 0xaf, 0x50)), 2));
        private static readonly Brush LabelBrush = Freeze(new SolidColorBrush(Color.FromRgb(0x9a, 0xa0, 0xaa)));

        /// <summary>Смещение слоёв переда/зада капсул в 3D: радиус кости * 0.75 — при виде в лоб/спину один слой почти полностью перекрывает другой (S20, E7).</summary>
        private const double FrontBackOffsetFrac = 0.75;

        /// <summary>Толщина слоёв переда/зада: ~85% прежней базовой капсулы — ядро поверхности (S20, E7).</summary>
        private const double FrontBackWidthFrac = 0.85;

        /// <summary>Смещение панелей торса: доли длины ноги (0.08 * рост в долях, S20).</summary>
        private const double TorsoPanelOffsetFrac = 0.08;

        /// <summary>Длина стрелки направления на полу: доли длины ноги (S20).</summary>
        private const double ArrowLengthFrac = 0.35;

        /// <summary>Непрозрачность стрелки на полу.</summary>
        private const double ArrowOpacity = 0.55;

        /// <summary>Угол косок наконечника стрелки от оси, радиан (~26°).</summary>
        private const double ArrowBarbAngleRad = 0.45;

        /// <summary>Высота центра сцены: камера смотрит на эту высоту, м (источник — GhostSceneView, T111f8ea2).</summary>
        private const double SceneCenterYm = GhostSceneView.SceneCenterYm;

        private double cameraYawRad;

        /// <summary>Цель камеры сцены в мире, м (S26): из SceneFollower при framed, иначе (0, 0); точка (targetXm, 0, targetZm) проецируется в (cx, FloorScreenY). Зеркало GhostSceneView для DrawFloor/DrawLabels.</summary>
        private double targetXm, targetZm;

        /// <summary>
        /// Кадр сцены с камерой, проекцией и измерениями пикселей (T111f8ea2): состояние ведёт GhostSceneView;
        /// холст держит зеркало кадра, флага кадра и цели камеры для тел отрисовки.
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

        /// <summary>Рисовать ли пол и сетку: миниатюры поз рисуют только фигуру (specs/player/trial-pre-game.md, S65, T69).</summary>
        public bool ShowFloor { get; set; } = true;

        /// <summary>Стрелка направления под призраком (S20): миниатюры и сцена входа рисуют без неё.</summary>
        public bool ShowDirectionArrow { get; set; } = true;

        /// <summary>
        /// Текущий масштаб сцены, пикселей на метр (зоны игрового экрана вдвоём,
        /// trial-duel S5, T107e): тот же кадр сцены, что ведёт рендер; кадра нет —
        /// запасной широкий вид, как в OnRender.
        /// </summary>
        public double ScalePxPerM => scene.EffectiveScale(ActualHeight / 3.2);

        /// <summary>Текущая линия пола сцены, пикселей от верха холста (зоны, trial-duel S5, T107e).</summary>
        public double FloorScreenY => sceneFrame.FloorScreenY;

        /// <summary>Непрозрачность призрака эталона (зоны рисуют бледный эталон, trial-duel S5, T107e): 1 — как в одиночной игре.</summary>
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

        /// <summary>Сдвиг головы призрака-эталона вбок, метры (specs/player/trial-gesture-menu.md, S81, T78): показ кивка и покачивания наставником.</summary>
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

        /// <summary>Часы для перерыва якоря (T110j): тесты подставляют свои; в игре — UtcNow.</summary>
        internal Func<DateTime> AnchorUtcNow
        {
            get => userAnchor.UtcNow;
            set => userAnchor.UtcNow = value;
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

        /// <summary>Длины костей для прямой кинематики обоих призраков (проба: одинаковые до калибровки).</summary>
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
        /// Статичный вид для миниатюр (specs/player/trial-pre-game.md, S65, T69):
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
        /// Высота позы эталона в метрах (specs/player/trial-pre-game.md, S65, T69): тот же габарит,
        /// что считает <see cref="ReferencePoseSize"/> (с капсулами, куполом и козырьком). Эталона нет — 0.
        /// </summary>
        public double ReferencePoseHeightM()
        {
            ReferencePoseSize(out _, out var heightM);
            return heightM;
        }

        /// <summary>
        /// Ширина позы эталона в метрах (specs/player/trial-pre-game.md, S65, T69b): тот же габарит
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
        /// Габарит нарисованной фигуры игрока в пикселях панели сцены (S123, T110f) — той же проекцией,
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
                DrawFloor(dc, w, h, cx, cy, scale);
            }
            if (reference != null)
            {
                DrawGhost(dc, reference, GhostSkin.ReferenceColor, GhostSkin.ReferenceSkin, null, ReferenceOpacity, cx, cy, scale, -groundShiftU, headShiftXM, headShiftYM);
            }

            var drawnUser = DrawnUserFrame();
            if (drawnUser != null)
            {
                DrawGhost(dc, drawnUser, GhostSkin.UserBaseColor, GhostSkin.UserSkin, userDeviation, 0.85, cx, cy, scale, 0.0);
            }

            // подписи на подложках поверх призраков (S41): призрак проходит под ними
            DrawLabels(dc, w, cx, cy, scale);
        }

        /// <summary>Цель камеры сцены из последнего кадра SceneFollower (S26) — общая для OnRender и ReferenceBounds: расчёт в GhostSceneView (T111f8ea2), зеркала targetXm/targetZm — для DrawFloor/DrawLabels.</summary>
        private void UpdateCameraTarget()
        {
            scene.UpdateCameraTarget();
            targetXm = scene.TargetXm;
            targetZm = scene.TargetZm;
        }

        /// <summary>
        /// Проекция точки мира (S18) относительно цели камеры (S26): сначала вычитается (targetXm, targetZm),
        /// затем поворот мира на -(yaw + фронт сцены) вокруг вертикали матрицей 3x3, камера на D м:
        /// f = D / (D + pz''), экран x' = cx + px''·f·s, y' = cy - (py - центр)·f·s.
        /// Без зеркала: вид призрака совпадает с ракурсом видео (сверено с keypoints2d по всем камерам).
        /// Тело в GhostSceneView (T111f8ea2).
        /// </summary>
        private Point Project(double x, double y, double z, double cx, double cy, double scale) =>
                scene.Project(x, y, z, cx, cy, scale);

        /// <summary>Перспективный множитель f той же проекции по (x, z) — для радиуса капсулы и толщины линий. Тело в GhostSceneView (T111f8ea2).</summary>
        private double DepthFactor(double x, double z) => scene.DepthFactor(x, z);

        /// <summary>Пол и сетка в 3D-проекции (S18): линии пола 4x4 м с шагом 1 м, повёрнутые yaw, с перспективой.</summary>
        private void DrawFloor(DrawingContext dc, double w, double h, double cx, double cy, double scale)
        {
            for (var m = -2; m <= 2; m++)
            {
                if (m != 0)
                {
                    FloorLine(dc, m, -2, m, 2, GridPen, cx, cy, scale); // вдоль z на x = m
                }

                FloorLine(dc, -2, m, 2, m, GridPen, cx, cy, scale);     // вдоль x на z = m
            }

            // зелёная линия пола поперёк взгляда камеры (S40): направление экранной горизонтали в мире
            // H = (cos θ, 0, −sin θ), θ = yaw + фронт сцены; от target − 4·H до target + 4·H линия
            // перпендикулярна взгляду, лежит на одной глубине (f = 1 на обоих концах), на экране
            // горизонтальна и не уходит за камеру; сетка вокруг мирового начала не двигается
            var th = cameraYawRad + GhostPoseSolver.StageFrontOffsetRad;
            var hx = Math.Cos(th);
            var hz = -Math.Sin(th);
            FloorLine(dc, targetXm - (4 * hx), targetZm - (4 * hz), targetXm + (4 * hx), targetZm + (4 * hz), FloorPen, cx, cy, scale);
        }

        /// <summary>
        /// Подписи сцены на подложках (S41), рисуются после призраков, чтобы те проходили под ними:
        /// «пол» у левого конца линии пола и заголовок панели у правого верхнего угла.
        /// </summary>
        private void DrawLabels(DrawingContext dc, double w, double cx, double cy, double scale)
        {
            if (!ShowLabels) { return; }

            // подпись «пол» прижата к левому краю панели на подложке (S40, S41, E53): линия пола
            // длиной 8 м уходит за край, левый конец вне панели; линия на экране горизонтальна
            // (на обоих концах f = 1), поэтому высота подписи — Y проекции точки цели;
            // текст на x = 12, чтобы подложка (левое поле 8) начиналась в 4 px от края и не обрезалась
            var floorY = Project(targetXm, 0, targetZm, cx, cy, scale).Y;
            TextOnPill(dc, MakeText("пол", 11, FloorPen.Brush), 12, floorY - 16);

            // подпись панели прижата к правому верхнему углу: слева её перекрывает HUD пробы;
            // позиция текста сохранена, подложка с полями 8 и 4 рисуется вокруг него
            var deg = (cameraYawRad * 180.0 / Math.PI).ToString("0", System.Globalization.CultureInfo.InvariantCulture);
            var title = MakeText("сцена 3D (азимут " + deg + "°), сетка пола 1 м", 13, LabelBrush);
            TextOnPill(dc, title, w - title.Width - 8, 6);
        }

        /// <summary>Линия на полу от (x1, 0, z1) до (x2, 0, z2) в проекции сцены.</summary>
        private void FloorLine(DrawingContext dc, double x1, double z1, double x2, double z2, Pen pen, double cx, double cy, double scale)
        {
            dc.DrawLine(pen, Project(x1, 0, z1, cx, cy, scale), Project(x2, 0, z2, cx, cy, scale));
        }

        /// <summary>Горизонтальный корень позы в мире: heading-фрейм на RootForward/RootSide (высота добавляется отдельно в Solve).
        /// internal: окно зовёт для зон игрового экрана вдвоём (trial-duel, T107f) — прежняя копия GhostRootOf удалена.</summary>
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

        /// <summary>Обёртка прямой кинематики: тело перенесено в GhostPoseSolver слово в слово (T111f8ea1); вызовы холста прежние.</summary>
        private static GhostJoints Solve(CanonicalFrame f, GhostLengths len, double rootShiftU, double headShiftXM = 0.0, double headShiftYM = 0.0) => GhostPoseSolver.Solve(f, len, rootShiftU, headShiftXM, headShiftYM);

        /// <summary>
        /// Прямая кинематика: корень от RootForward/RootSide/RootHeight с heading, торс по lean/turn, кости по направлениям
        /// канонической позы. Разметка переда/зада (S20): конечности — конусы с закруглёнными концами тремя слоями
        /// (ободок + перед/зад со смещением в 3D по fwdT до проекции, ближний слой поверх дальнего), панели торса
        /// ±fwdT*0.08*leg, бейсболка с козырьком вперёд по heading, стрелка направления на полу от проекции корня
        /// вперёд по heading.
        /// rootShiftU — сдвиг корня по вертикали в долях длины ноги (S32: эталон опускается на пол, у пользователя 0).
        /// </summary>
        private void DrawGhost(DrawingContext dc, CanonicalFrame f, Color baseColor, GhostSkin skin, double[]? deviation, double opacity, double cx, double cy, double scale, double rootShiftU, double headShiftXM = 0.0, double headShiftYM = 0.0)
        {
            var l = lengths;
            var j = Solve(f, l, rootShiftU, headShiftXM, headShiftYM); // сдвиг головы только у эталона (S81, T78)
            var leg = Math.Max(l.LegLength, 0.1);

            // экран: 3D-проекция сцены (S18), зеркало внутри Project; F — перспективный множитель для радиусов
            Point P(GhostVec p) => Project(p.X, p.Y, p.Z, cx, cy, scale);
            double F(GhostVec p) => DepthFactor(p.X, p.Z);
            void Line(GhostVec a, GhostVec b, double widthPx, Color color, double alpha)
            {
                var brush = GhostSkin.Fade(color, alpha);
                dc.DrawLine(new Pen(brush, widthPx) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, P(a), P(b));
            }

            // капсула конечности — конус с закруглёнными концами (S43): пиксельный радиус каждого конца =
            // радиус сустава в метрах × scale × глубина конца; три слоя одной формы (S20, E7): тонкий
            // ободок базы, поверх зад и перед ядром ~85% со смещением концов в 3D по fwdT до проекции;
            // слои красятся цветом стороны (S1 trial-ghost-sides.md): чётные индексы — левые кости
            // (uArmL, lArmL, thighL, shinL), нечётные — правые; ближний к камере слой рисуется последним —
            // сзади виден тёмный оттенок стороны, спереди яркий, в профиль слои сходятся на ребре ободка
            void Capsule(int index, GhostVec a, GhostVec b, double radiusA, double radiusB)
            {
                if (!f.BoneValid[index])
                {
                    return;
                }

                void Cone(GhostVec from, GhostVec to, double raPx, double rbPx, Color color, double alpha)
                {
                    dc.DrawGeometry(GhostSkin.Fade(color, alpha), null, ConeGeometry(P(from), P(to), raPx, rbPx));
                }

                var raPx = radiusA * scale * F(a);
                var rbPx = radiusB * scale * F(b);
                var side = (index & 1) == 0 ? skin.Left : skin.Right;
                var paint = deviation != null ? GhostSkin.DeviationColor(deviation[index], baseColor) : side.Rim;
                Cone(a, b, raPx, rbPx, paint, 1.0);
                var offA = j.FwdT * (radiusA * FrontBackOffsetFrac);
                var offB = j.FwdT * (radiusB * FrontBackOffsetFrac);
                var layerRa = raPx * FrontBackWidthFrac;
                var layerRb = rbPx * FrontBackWidthFrac;
                if (F(a + offA) >= F(a - offA))
                {
                    Cone(a - offA, b - offB, layerRa, layerRb, side.Back, skin.BackOpacity);
                    Cone(a + offA, b + offB, layerRa, layerRb, side.Front, skin.FrontOpacity);
                }
                else
                {
                    Cone(a + offA, b + offB, layerRa, layerRb, side.Front, skin.FrontOpacity);
                    Cone(a - offA, b - offB, layerRa, layerRb, side.Back, skin.BackOpacity);
                }
            }

            // стрелка направления на полу (S20): от проекции корня на пол вперёд по heading, до полупрозрачной фигуры
            if (ShowDirectionArrow)
            {
                var rootFloor = new GhostVec(j.Root.X, 0, j.Root.Z);
                var arrowLen = ArrowLengthFrac * leg;
                var arrowTip = rootFloor + (j.FwdH * arrowLen);
                var arrowWidth = Math.Max(2.0 * F(rootFloor), 1.5);
                Line(rootFloor, arrowTip, arrowWidth, baseColor, ArrowOpacity);
                var barbLen = arrowLen * 0.3;
                Line(arrowTip, arrowTip + (GhostVec.RotateY(j.FwdH, ArrowBarbAngleRad) * (-barbLen)), arrowWidth * 0.8, baseColor, ArrowOpacity);
                Line(arrowTip, arrowTip + (GhostVec.RotateY(j.FwdH, -ArrowBarbAngleRad) * (-barbLen)), arrowWidth * 0.8, baseColor, ArrowOpacity);
            }

            dc.PushOpacity(opacity);

            // туловище: базовый четырёхугольник с краской отклонений + панели переда/зада ±fwdT (S20)
            Color torsoColor;
            if (deviation != null)
            {
                var sum = 0.0;
                var n = 0;
                for (var i = 0; i < deviation.Length; i++)
                {
                    if (f.BoneValid[i])
                    {
                        sum += deviation[i];
                        n++;
                    }
                }

                torsoColor = n > 0 ? GhostSkin.DeviationColor(sum / n, baseColor) : baseColor;
            }
            else
            {
                torsoColor = baseColor;
            }

            var torsoBrush = new SolidColorBrush(torsoColor);
            var fNeck = F(j.Neck); // толщина торса и позвоночника по глубине шеи
            dc.DrawGeometry(torsoBrush, new Pen(torsoBrush, 0.04 * scale * fNeck) { LineJoin = PenLineJoin.Round }, Quad(P(j.ShL), P(j.ShR), P(j.HipR), P(j.HipL)));

            // панели торса: те же слои перед/зад, что у капсул; ближний к камере поверх
            var panelOff = j.FwdT * (TorsoPanelOffsetFrac * leg);
            var panelPenWidth = 0.02 * scale * fNeck;
            var frontNearer = F(j.Neck + panelOff) >= F(j.Neck - panelOff);
            void Panel(GhostVec off, Color color, double alpha)
            {
                var brush = GhostSkin.Fade(color, alpha);
                dc.DrawGeometry(brush, new Pen(brush, panelPenWidth) { LineJoin = PenLineJoin.Round }, Quad(P(j.ShL + off), P(j.ShR + off), P(j.HipR + off), P(j.HipL + off)));
            }

            if (frontNearer)
            {
                Panel(-panelOff, skin.Back, skin.PanelBackOpacity);
                Panel(panelOff, skin.Front, skin.PanelFrontOpacity);
            }
            else
            {
                Panel(panelOff, skin.Front, skin.PanelFrontOpacity);
                Panel(-panelOff, skin.Back, skin.PanelBackOpacity);
            }

            dc.DrawLine(new Pen(torsoBrush, 0.02 * scale * fNeck) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round }, P(j.Root), P(j.Neck));

            // голова и бейсболка (S20, S27): купол — верх эллипса головы над хордой, увеличен на 6%,
            // сплошная заливка Cap — виден спереди, сзади и сбоку; козырёк наклонён вниз на 22° и
            // торчит вперёд по heading — маркер переда фигуры. Порядок: сзади козырёк за головой —
            // рисуется до эллипса, спереди — после эллипса и до купола
            var fHead = F(j.HeadC);
            var headP = P(j.HeadC);
            var rx = l.HeadR * scale * fHead;
            var ry = l.HeadR * 1.15 * scale * fHead;
            var capK = 0.25; // хорда купола на 0.25*ry выше центра эллипса головы
            var capRx = rx * 1.06;
            var capRy = ry * 1.06;
            var capHalfW = capRx * Math.Sqrt(1 - (capK * capK));
            var capChordY = headP.Y - (capK * capRy);
            var tilt = 22 * Math.PI / 180; // козырёк наклонён вниз (S27)
            var fv = (j.FwdH * Math.Cos(tilt)) - (new GhostVec(0, 1, 0) * Math.Sin(tilt));
            var brimBaseL = j.HeadC - (j.LeftH * (0.85 * l.HeadR)) + (new GhostVec(0, 1, 0) * (0.2 * l.HeadR));
            var brimBaseR = j.HeadC + (j.LeftH * (0.85 * l.HeadR)) + (new GhostVec(0, 1, 0) * (0.2 * l.HeadR));
            var brimTipL = brimBaseL + (fv * (GhostPoseSolver.CapBrimForwardFrac * l.HeadR)) + (j.LeftH * (0.55 * l.HeadR));
            var brimTipR = brimBaseR + (fv * (GhostPoseSolver.CapBrimForwardFrac * l.HeadR)) - (j.LeftH * (0.55 * l.HeadR));
            void Brim()
            {
                dc.DrawGeometry(GhostSkin.Fade(skin.Brim, 1.0), null, Quad(P(brimBaseL), P(brimBaseR), P(brimTipR), P(brimTipL)));
            }

            var brimAhead = F(j.HeadC + (fv * (GhostPoseSolver.CapBrimForwardFrac * l.HeadR * 0.5))) > fHead;
            if (!brimAhead)
            {
                Brim();
            }

            dc.DrawEllipse(torsoBrush, null, headP, rx, ry);
            if (brimAhead)
            {
                Brim();
            }

            var crown = new StreamGeometry();
            using (var ctx = crown.Open())
            {
                ctx.BeginFigure(new Point(headP.X - capHalfW, capChordY), true, true);
                ctx.ArcTo(new Point(headP.X + capHalfW, capChordY), new Size(capRx, capRy), 0, false, SweepDirection.Clockwise, true, false);
            }

            crown.Freeze();
            dc.DrawGeometry(GhostSkin.Fade(skin.Cap, 1.0), null, crown);

            // капсулы по костям: индекс = порядок CanonicalFrame.BoneNames (индекс отклонения и цвет
            // стороны — чётные левые, нечётные правые, S1 trial-ghost-sides.md); радиусы суставов
            // (S43): соседние сегменты делят радиус в общем суставе (колено и локоть — среднее соседних)
            var rHip = 0.17 * l.Thigh;
            var rKnee = 0.5 * ((0.17 * l.Thigh) + (0.12 * l.Shin));
            var rAnkle = 0.12 * l.Shin;
            var rSh = 0.17 * l.UpperArm;
            var rElbow = 0.5 * ((0.17 * l.UpperArm) + (0.14 * l.LowerArm));
            var rWrist = 0.14 * l.LowerArm;
            Capsule(0, j.ShL, j.ElbowL, rSh, rElbow);
            Capsule(1, j.ShR, j.ElbowR, rSh, rElbow);
            Capsule(2, j.ElbowL, j.WristL, rElbow, rWrist);
            Capsule(3, j.ElbowR, j.WristR, rElbow, rWrist);
            Capsule(4, j.HipL, j.KneeL, rHip, rKnee);
            Capsule(5, j.HipR, j.KneeR, rHip, rKnee);
            Capsule(6, j.KneeL, j.AnkleL, rKnee, rAnkle);
            Capsule(7, j.KneeR, j.AnkleR, rKnee, rAnkle);

            dc.Pop();
        }

        /// <summary>Четырёхугольник по четырём экранным точкам (торс, панели, козырёк): тело в GhostRenderHelpers (T111f8ea2).</summary>
        private static StreamGeometry Quad(Point a, Point b, Point c, Point d) => GhostRenderHelpers.Quad(a, b, c, d);

        /// <summary>
        /// Конус с закруглёнными концами (S43): замкнутая фигура по двум экранным точкам и пиксельным
        /// радиусам концов (ra у точки a, rb у точки b; rb может равняться ra). Боковые стороны — внешние
        /// касательные окружностей концов, торцы — дуги радиусов rb и ra; вырожденный случай (концы
        /// совпали) — эллипс радиуса max(ra, rb). Тело в GhostRenderHelpers (T111f8ea2).
        /// </summary>
        private static StreamGeometry ConeGeometry(Point a, Point b, double ra, double rb) => GhostRenderHelpers.ConeGeometry(a, b, ra, rb);

        /// <summary>Текст подписи (S41): тело в GhostRenderHelpers (T111f8ea2), холст даёт пиксели на DIP своего элемента.</summary>
        private FormattedText MakeText(string text, double size, Brush brush) => GhostRenderHelpers.MakeText(text, size, brush, VisualTreeHelper.GetDpi(this).PixelsPerDip);

        /// <summary>Подпись на пилюле-подложке (S41): тело в GhostRenderHelpers (T111f8ea2).</summary>
        private void TextOnPill(DrawingContext dc, FormattedText text, double x, double y) => GhostRenderHelpers.TextOnPill(dc, text, x, y);

        private static T Freeze<T>(T freezable)
            where T : Freezable
        {
            freezable.Freeze();
            return freezable;
        }
    }
}
