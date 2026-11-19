using System;
using System.Collections.Generic;
using PocketGrove.Engine;
using PocketGrove.UnityAdapter;
using UnityEngine;

namespace PocketGrove.Gameplay
{
    public sealed class PocketGroveBoardController : MonoBehaviour
    {
        private const float ReferenceWidth = 1080f;
        private const float ReferenceHeight = 1920f;
        private const float CellSize = 112.5f;

        private static readonly Rect BoardRect = new Rect(90f, 300f, 900f, 900f);
        private static readonly Color BackgroundColor = new Color(0.055f, 0.075f, 0.09f);
        private static readonly Color PanelColor = new Color(0.105f, 0.14f, 0.16f);
        private static readonly Color EmptyCellColor = new Color(0.16f, 0.21f, 0.23f);
        private static readonly Color FilledCellColor = new Color(0.38f, 0.82f, 0.64f);
        private static readonly Color PreviewIllegalColor = new Color(0.95f, 0.35f, 0.35f, 0.68f);
        private static readonly Color AccentColor = new Color(0.98f, 0.75f, 0.28f);

        private readonly List<int> _flashRows = new List<int>();
        private readonly List<int> _flashColumns = new List<int>();
        private readonly Dictionary<string, Texture2D> _pieceTextures = new Dictionary<string, Texture2D>();
        private readonly string?[,] _boardPieceIds = new string?[8, 8];

        private PuzzleGame _game = null!;
        private BoardCoordinateMapper _coordinateMapper = null!;
        private int _dragTrayIndex = -1;
        private Vector2 _pointerReference;
        private GridPosition _previewOrigin;
        private bool _hasPreviewOrigin;
        private bool _previewIsLegal;
        private float _clearFlashUntil;
        private string _message = "Drag a piece onto the board";
        private uint _seed;

        private Texture2D _backgroundTexture = null!;
        private Texture2D _panelTexture = null!;
        private Texture2D _emptyCellTexture = null!;
        private Texture2D _filledCellTexture = null!;
        private Texture2D _illegalPreviewTexture = null!;
        private Texture2D _accentTexture = null!;
        private Texture2D _highlightTexture = null!;
        private Texture2D _shadowTexture = null!;
        private GUIStyle _titleStyle = null!;
        private GUIStyle _scoreStyle = null!;
        private GUIStyle _bodyStyle = null!;
        private GUIStyle _centerStyle = null!;
        private GUIStyle _buttonStyle = null!;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void EnsureControllerExists()
        {
            if (FindFirstObjectByType<PocketGroveBoardController>() != null)
            {
                return;
            }

            var host = new GameObject("Pocket Grove Game");
            host.AddComponent<PocketGroveBoardController>();
        }

        private void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;
            _coordinateMapper = new BoardCoordinateMapper(BoardRect.x, BoardRect.y, CellSize);
            CreateVisualResources();
            StartNewGame();
        }

        private void OnDestroy()
        {
            Destroy(_backgroundTexture);
            Destroy(_panelTexture);
            Destroy(_emptyCellTexture);
            Destroy(_filledCellTexture);
            Destroy(_illegalPreviewTexture);
            Destroy(_accentTexture);
            Destroy(_highlightTexture);
            Destroy(_shadowTexture);
            foreach (var texture in _pieceTextures.Values)
            {
                Destroy(texture);
            }

            _pieceTextures.Clear();
        }

        private void Update()
        {
            if (!TryReadPointer(out var screenPosition, out var pressed, out var held, out var released))
            {
                return;
            }

            _pointerReference = ScreenToReference(screenPosition);

            if (pressed && !_game.IsGameOver)
            {
                BeginDrag(_pointerReference);
            }

            if (_dragTrayIndex < 0)
            {
                return;
            }

            if (held)
            {
                RefreshPreview();
            }

            if (released)
            {
                RefreshPreview();
                CompleteDrag();
            }
        }

        private void OnGUI()
        {
            EnsureStyles();

            var oldMatrix = GUI.matrix;
            var oldColor = GUI.color;
            var scale = GetReferenceScale();
            var offset = GetReferenceOffset(scale);
            GUI.matrix = Matrix4x4.TRS(new Vector3(offset.x, offset.y, 0f), Quaternion.identity, new Vector3(scale, scale, 1f));

            GUI.DrawTexture(new Rect(0f, 0f, ReferenceWidth, ReferenceHeight), _backgroundTexture);
            GUI.Label(new Rect(60f, 54f, 960f, 92f), "POCKET GROVE", _titleStyle);
            GUI.Label(new Rect(60f, 145f, 470f, 70f), $"Score  {_game.Score}", _scoreStyle);
            GUI.Label(new Rect(550f, 145f, 470f, 70f), $"Combo  {_game.Combo}", _scoreStyle);
            GUI.Label(new Rect(60f, 220f, 960f, 52f), $"Seed {_seed}  •  Move {_game.MoveCount}", _centerStyle);

            DrawBoard();
            DrawTray();

            GUI.Label(new Rect(60f, 1660f, 960f, 72f), _message, _centerStyle);
            GUI.Label(new Rect(80f, 1745f, 920f, 80f), "Place all three pieces to refresh the tray. Complete rows and columns to build a combo.", _bodyStyle);

            if (_game.IsGameOver)
            {
                DrawGameOver();
            }

            GUI.color = oldColor;
            GUI.matrix = oldMatrix;
        }

        private void DrawBoard()
        {
            GUI.DrawTexture(new Rect(BoardRect.x - 18f, BoardRect.y - 18f, BoardRect.width + 36f, BoardRect.height + 36f), _panelTexture);

            for (var row = 0; row < _game.Board.Height; row++)
            {
                for (var column = 0; column < _game.Board.Width; column++)
                {
                    var cellRect = CellRect(row, column, 5f);
                    var occupied = _game.Board.IsOccupied(new GridPosition(row, column));
                    if (occupied)
                    {
                        DrawBlockCell(cellRect, TextureForPieceId(_boardPieceIds[row, column]));
                    }
                    else
                    {
                        GUI.DrawTexture(cellRect, _emptyCellTexture);
                    }
                }
            }

            if (_dragTrayIndex >= 0 && _hasPreviewOrigin)
            {
                var piece = _game.Tray[_dragTrayIndex];
                if (piece != null)
                {
                    DrawPieceOnBoard(
                        piece,
                        _previewOrigin,
                        _previewIsLegal ? TextureForPiece(piece) : _illegalPreviewTexture,
                        _previewIsLegal ? 0.72f : 1f);
                }
            }

            if (Time.unscaledTime < _clearFlashUntil)
            {
                var remaining = Mathf.Clamp01((_clearFlashUntil - Time.unscaledTime) / 0.42f);
                var oldColor = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, remaining * 0.78f);
                foreach (var row in _flashRows)
                {
                    GUI.DrawTexture(new Rect(BoardRect.x, BoardRect.y + (row * CellSize), BoardRect.width, CellSize), _accentTexture);
                }

                foreach (var column in _flashColumns)
                {
                    GUI.DrawTexture(new Rect(BoardRect.x + (column * CellSize), BoardRect.y, CellSize, BoardRect.height), _accentTexture);
                }

                GUI.color = oldColor;
            }
        }

        private void DrawTray()
        {
            GUI.Label(new Rect(60f, 1240f, 960f, 64f), "YOUR PIECES", _scoreStyle);

            for (var index = 0; index < 3; index++)
            {
                var slotRect = TraySlotRect(index);
                GUI.DrawTexture(slotRect, _panelTexture);
                var piece = _game.Tray[index];
                if (piece == null || index == _dragTrayIndex)
                {
                    continue;
                }

                DrawPieceInRect(piece, slotRect, TextureForPiece(piece), 58f);
            }

            if (_dragTrayIndex >= 0)
            {
                var piece = _game.Tray[_dragTrayIndex];
                if (piece != null)
                {
                    DrawPieceCentered(piece, _pointerReference, _previewIsLegal ? TextureForPiece(piece) : _illegalPreviewTexture, 82f);
                }
            }
        }

        private void DrawGameOver()
        {
            GUI.DrawTexture(new Rect(120f, 650f, 840f, 520f), _panelTexture);
            GUI.Label(new Rect(180f, 720f, 720f, 90f), "GROVE FULL", _titleStyle);
            GUI.Label(new Rect(180f, 825f, 720f, 120f), $"Final score: {_game.Score}\nMoves: {_game.MoveCount}", _centerStyle);
            if (GUI.Button(new Rect(300f, 995f, 480f, 100f), "START A NEW RUN", _buttonStyle))
            {
                StartNewGame();
            }
        }

        private void BeginDrag(Vector2 pointer)
        {
            for (var index = 0; index < 3; index++)
            {
                if (_game.Tray[index] != null && TraySlotRect(index).Contains(pointer))
                {
                    _dragTrayIndex = index;
                    _message = "Release over the board to place";
                    RefreshPreview();
                    return;
                }
            }
        }

        private void RefreshPreview()
        {
            var piece = _game.Tray[_dragTrayIndex];
            if (piece == null)
            {
                CancelDrag();
                return;
            }

            GetPieceSize(piece, out var rows, out var columns);
            _hasPreviewOrigin = _coordinateMapper.TryMapPieceCenter(
                _pointerReference.x,
                _pointerReference.y,
                rows,
                columns,
                out _previewOrigin);
            _previewIsLegal = _hasPreviewOrigin && _game.Board.CanPlace(piece, _previewOrigin);
        }

        private void CompleteDrag()
        {
            if (!_previewIsLegal)
            {
                _message = "That piece does not fit there";
                CancelDrag();
                return;
            }

            PlacePieceAndUpdateVisuals(_dragTrayIndex, _previewOrigin);
            CancelDrag(false);
        }

        private MoveResult PlacePieceAndUpdateVisuals(int trayIndex, GridPosition origin, float clearFlashSeconds = 0.42f)
        {
            var piece = _game.Tray[trayIndex]!;
            var result = _game.PlacePiece(trayIndex, origin);
            ApplyPieceColor(piece, origin);
            ClearVisualLines(result.Placement.ClearedRows, result.Placement.ClearedColumns);
            _flashRows.Clear();
            _flashRows.AddRange(result.Placement.ClearedRows);
            _flashColumns.Clear();
            _flashColumns.AddRange(result.Placement.ClearedColumns);

            if (result.Placement.ClearedLineCount > 0)
            {
                _clearFlashUntil = Time.unscaledTime + clearFlashSeconds;
                _message = result.Combo > 1
                    ? $"Combo {result.Combo}! +{result.ScoreDelta}"
                    : $"Line clear! +{result.ScoreDelta}";
            }
            else
            {
                _message = result.TrayRefreshed ? "New pieces are ready" : $"Placed +{result.ScoreDelta}";
            }

            if (result.IsGameOver)
            {
                _message = "No remaining piece fits";
            }

            return result;
        }

        private void CancelDrag(bool resetMessage = false)
        {
            _dragTrayIndex = -1;
            _hasPreviewOrigin = false;
            _previewIsLegal = false;
            if (resetMessage)
            {
                _message = "Drag a piece onto the board";
            }
        }

        private void StartNewGame()
        {
            var ticks = unchecked((uint)DateTime.UtcNow.Ticks);
            var seed = ticks ^ unchecked((uint)Environment.TickCount);
            if (seed == 0)
            {
                seed = 1;
            }

            StartGame(seed);
        }

        private void StartGame(uint seed)
        {
            _seed = seed;
            _game = new PuzzleGame(seed);
            Array.Clear(_boardPieceIds, 0, _boardPieceIds.Length);
            _flashRows.Clear();
            _flashColumns.Clear();
            _clearFlashUntil = 0f;
            _message = "Drag a piece onto the board";
            CancelDrag();
        }

#if UNITY_EDITOR
        public void RunEditorFullRunVerification()
        {
            StartGame(2025121447u);
            var moves = new[]
            {
                new EditorVerificationMove(2, 2, 1),
                new EditorVerificationMove(1, 6, 3),
                new EditorVerificationMove(0, 1, 4),
                new EditorVerificationMove(1, 4, 6),
                new EditorVerificationMove(0, 4, 1),
                new EditorVerificationMove(2, 5, 0),
                new EditorVerificationMove(1, 3, 3),
                new EditorVerificationMove(0, 0, 6),
                new EditorVerificationMove(2, 0, 2),
                new EditorVerificationMove(1, 7, 3)
            };

            foreach (var move in moves)
            {
                PlacePieceAndUpdateVisuals(move.TrayIndex, new GridPosition(move.Row, move.Column));
            }

            if (!_game.IsGameOver)
            {
                throw new InvalidOperationException("Editor full-run verification did not reach game over.");
            }

            Debug.Log($"Pocket Grove editor full-run verified: seed {_seed}, score {_game.Score}, moves {_game.MoveCount}, game over {_game.IsGameOver}.");
        }

        public void RunEditorSimultaneousClearVerification()
        {
            const uint seed = 1u;
            var occupied = new List<GridPosition>();
            for (var index = 1; index < 8; index++)
            {
                occupied.Add(new GridPosition(0, index));
                occupied.Add(new GridPosition(index, 0));
            }

            _seed = seed;
            _game = new PuzzleGame(seed, new BoardState(8, 8, occupied), new[] { PieceLibrary.Single });
            Array.Clear(_boardPieceIds, 0, _boardPieceIds.Length);
            foreach (var cell in occupied)
            {
                _boardPieceIds[cell.Row, cell.Column] = PieceLibrary.Single.Id;
            }

            _flashRows.Clear();
            _flashColumns.Clear();
            _clearFlashUntil = 0f;
            CancelDrag();

            var result = PlacePieceAndUpdateVisuals(0, new GridPosition(0, 0), 10f);
            if (result.Placement.ClearedRows.Count != 1 ||
                result.Placement.ClearedRows[0] != 0 ||
                result.Placement.ClearedColumns.Count != 1 ||
                result.Placement.ClearedColumns[0] != 0)
            {
                throw new InvalidOperationException("Editor simultaneous-clear verification did not clear row 0 and column 0.");
            }

            Debug.Log($"Pocket Grove editor simultaneous clear verified: row 0, column 0, score {_game.Score}, combo {_game.Combo}.");
        }

        private readonly struct EditorVerificationMove
        {
            public EditorVerificationMove(int trayIndex, int row, int column)
            {
                TrayIndex = trayIndex;
                Row = row;
                Column = column;
            }

            public int TrayIndex { get; }
            public int Row { get; }
            public int Column { get; }
        }
#endif

        private static Rect TraySlotRect(int index)
        {
            return new Rect(50f + (index * 340f), 1320f, 300f, 285f);
        }

        private static Rect CellRect(int row, int column, float inset)
        {
            return new Rect(
                BoardRect.x + (column * CellSize) + inset,
                BoardRect.y + (row * CellSize) + inset,
                CellSize - (inset * 2f),
                CellSize - (inset * 2f));
        }

        private void DrawPieceOnBoard(PieceDefinition piece, GridPosition origin, Texture texture, float alpha)
        {
            var oldColor = GUI.color;
            GUI.color = new Color(oldColor.r, oldColor.g, oldColor.b, oldColor.a * alpha);
            foreach (var relative in piece.Cells)
            {
                var row = origin.Row + relative.Row;
                var column = origin.Column + relative.Column;
                if (row < 0 || row >= 8 || column < 0 || column >= 8)
                {
                    continue;
                }

                DrawBlockCell(CellRect(row, column, 8f), texture);
            }

            GUI.color = oldColor;
        }

        private void DrawPieceInRect(PieceDefinition piece, Rect bounds, Texture texture, float cellSize)
        {
            GetPieceSize(piece, out var rows, out var columns);
            var width = columns * cellSize;
            var height = rows * cellSize;
            var topLeft = new Vector2(bounds.center.x - (width * 0.5f), bounds.center.y - (height * 0.5f));
            DrawPieceAt(piece, topLeft, texture, cellSize);
        }

        private void DrawPieceCentered(PieceDefinition piece, Vector2 center, Texture texture, float cellSize)
        {
            GetPieceSize(piece, out var rows, out var columns);
            var topLeft = new Vector2(center.x - (columns * cellSize * 0.5f), center.y - (rows * cellSize * 0.5f));
            DrawPieceAt(piece, topLeft, texture, cellSize);
        }

        private void DrawPieceAt(PieceDefinition piece, Vector2 topLeft, Texture texture, float cellSize)
        {
            foreach (var cell in piece.Cells)
            {
                DrawBlockCell(
                    new Rect(
                        topLeft.x + (cell.Column * cellSize) + 4f,
                        topLeft.y + (cell.Row * cellSize) + 4f,
                        cellSize - 8f,
                        cellSize - 8f),
                    texture);
            }
        }

        private void DrawBlockCell(Rect rect, Texture texture)
        {
            var oldColor = GUI.color;
            GUI.DrawTexture(rect, texture);

            var bevel = Mathf.Max(3f, Mathf.Min(rect.width, rect.height) * 0.12f);
            var inset = bevel * 0.55f;

            GUI.color = new Color(1f, 1f, 1f, oldColor.a * 0.22f);
            GUI.DrawTexture(new Rect(rect.x + inset, rect.y + inset, rect.width - (inset * 2f), bevel), _highlightTexture);
            GUI.DrawTexture(new Rect(rect.x + inset, rect.y + inset, bevel, rect.height - (inset * 2f)), _highlightTexture);

            GUI.color = new Color(1f, 1f, 1f, oldColor.a * 0.30f);
            GUI.DrawTexture(new Rect(rect.x + inset, rect.yMax - bevel - inset, rect.width - (inset * 2f), bevel), _shadowTexture);
            GUI.DrawTexture(new Rect(rect.xMax - bevel - inset, rect.y + inset, bevel, rect.height - (inset * 2f)), _shadowTexture);

            GUI.color = new Color(1f, 1f, 1f, oldColor.a * 0.07f);
            GUI.DrawTexture(
                new Rect(
                    rect.x + bevel,
                    rect.y + bevel,
                    rect.width - (bevel * 2f),
                    rect.height - (bevel * 2f)),
                _highlightTexture);

            GUI.color = oldColor;
        }

        private static void GetPieceSize(PieceDefinition piece, out int rows, out int columns)
        {
            rows = 0;
            columns = 0;
            foreach (var cell in piece.Cells)
            {
                rows = Math.Max(rows, cell.Row + 1);
                columns = Math.Max(columns, cell.Column + 1);
            }
        }

        private void ApplyPieceColor(PieceDefinition piece, GridPosition origin)
        {
            foreach (var relative in piece.Cells)
            {
                _boardPieceIds[origin.Row + relative.Row, origin.Column + relative.Column] = piece.Id;
            }
        }

        private void ClearVisualLines(IReadOnlyList<int> rows, IReadOnlyList<int> columns)
        {
            foreach (var row in rows)
            {
                for (var column = 0; column < _boardPieceIds.GetLength(1); column++)
                {
                    _boardPieceIds[row, column] = null;
                }
            }

            foreach (var column in columns)
            {
                for (var row = 0; row < _boardPieceIds.GetLength(0); row++)
                {
                    _boardPieceIds[row, column] = null;
                }
            }
        }

        private Texture2D TextureForPiece(PieceDefinition piece)
        {
            return TextureForPieceId(piece.Id);
        }

        private Texture2D TextureForPieceId(string? pieceId)
        {
            return pieceId != null && _pieceTextures.TryGetValue(pieceId, out var texture)
                ? texture
                : _filledCellTexture;
        }

        private Vector2 ScreenToReference(Vector2 screenPosition)
        {
            var scale = GetReferenceScale();
            var offset = GetReferenceOffset(scale);
            return new Vector2(
                (screenPosition.x - offset.x) / scale,
                ((Screen.height - screenPosition.y) - offset.y) / scale);
        }

        private static float GetReferenceScale()
        {
            return Mathf.Min(Screen.width / ReferenceWidth, Screen.height / ReferenceHeight);
        }

        private static Vector2 GetReferenceOffset(float scale)
        {
            return new Vector2(
                (Screen.width - (ReferenceWidth * scale)) * 0.5f,
                (Screen.height - (ReferenceHeight * scale)) * 0.5f);
        }

        private static bool TryReadPointer(
            out Vector2 position,
            out bool pressed,
            out bool held,
            out bool released)
        {
            if (Input.touchCount > 0)
            {
                var touch = Input.GetTouch(0);
                position = touch.position;
                pressed = touch.phase == TouchPhase.Began;
                held = touch.phase == TouchPhase.Began || touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary;
                released = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;
                return true;
            }

            position = Input.mousePosition;
            pressed = Input.GetMouseButtonDown(0);
            held = Input.GetMouseButton(0);
            released = Input.GetMouseButtonUp(0);
            return pressed || held || released;
        }

        private void CreateVisualResources()
        {
            _backgroundTexture = MakeTexture(BackgroundColor);
            _panelTexture = MakeTexture(PanelColor);
            _emptyCellTexture = MakeTexture(EmptyCellColor);
            _filledCellTexture = MakeTexture(FilledCellColor);
            _illegalPreviewTexture = MakeTexture(PreviewIllegalColor);
            _accentTexture = MakeTexture(AccentColor);
            _highlightTexture = MakeTexture(Color.white);
            _shadowTexture = MakeTexture(Color.black);

            foreach (var piece in PieceLibrary.All)
            {
                var hexColor = PieceColorPalette.GetHexColor(piece.Id);
                if (!ColorUtility.TryParseHtmlString(hexColor, out var color))
                {
                    throw new InvalidOperationException($"Invalid palette color {hexColor} for {piece.Id}.");
                }

                _pieceTextures.Add(piece.Id, MakeTexture(color));
            }
        }

        private void EnsureStyles()
        {
            if (_titleStyle != null)
            {
                return;
            }

            _titleStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 58,
                fontStyle = FontStyle.Bold,
                normal = { textColor = Color.white }
            };
            _scoreStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 40,
                fontStyle = FontStyle.Bold,
                normal = { textColor = AccentColor }
            };
            _bodyStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 28,
                wordWrap = true,
                normal = { textColor = new Color(0.75f, 0.82f, 0.84f) }
            };
            _centerStyle = new GUIStyle(_bodyStyle)
            {
                fontSize = 30,
                normal = { textColor = Color.white }
            };
            _buttonStyle = new GUIStyle(GUI.skin.button)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = 30,
                fontStyle = FontStyle.Bold,
                normal = { textColor = BackgroundColor, background = _accentTexture },
                hover = { textColor = BackgroundColor, background = _accentTexture },
                active = { textColor = Color.white, background = _filledCellTexture }
            };
        }

        private static Texture2D MakeTexture(Color color)
        {
            var texture = new Texture2D(1, 1, TextureFormat.RGBA32, false)
            {
                name = "Pocket Grove UI Color",
                hideFlags = HideFlags.HideAndDontSave,
                filterMode = FilterMode.Point
            };
            texture.SetPixel(0, 0, color);
            texture.Apply();
            return texture;
        }
    }
}
