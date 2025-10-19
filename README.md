# Blazor プレレンダリング サンプル

Blazor Web App (.NET 8) におけるプレレンダリングの動作を理解し、API の二重呼び出し問題を解決する方法を学ぶためのサンプルプロジェクトです。

## 概要

Blazor の Interactive Server モードでは、初回ページロード時に以下の2つのフェーズが実行されます：

1. **プレレンダリングフェーズ**：静的な HTML を生成（`OnInitializedAsync` が実行される）
2. **インタラクティブフェーズ**：SignalR 接続確立後に再度実行（`OnInitializedAsync` が再実行される）

この仕組みにより、`OnInitializedAsync` 内の処理が **2回実行** されます。API 呼び出しを含む場合、同じデータを2回取得してしまうという問題が発生します。

このプロジェクトでは、問題の再現と3つの解決策を提供します。

## 必要要件

- .NET 8.0 SDK
- Visual Studio 2022 または Visual Studio Code

## セットアップ

```bash
# リポジトリのクローン
git clone <repository-url>
cd BlazorPrerenderingSample

# ビルド
dotnet build

# 実行（方法1：推奨）
dotnet "bin/Debug/net8.0/BlazorPrerenderingSample.dll"

# 実行（方法2：Visual Studio）
# Visual Studio でプロジェクトを開いて F5 キーで実行
```

アプリケーションは `http://localhost:5000` で起動します（ポートは環境により異なる場合があります）。

**注意**: 一部の環境では `dotnet run` コマンドが正常に動作しない場合があります。その場合は DLL を直接実行するか、Visual Studio から実行してください。

## デモページ

### ホームページ (`/`)
- プレレンダリングの概要説明
- 各デモページへのリンク

### 問題再現ページ (`/problem`)
プレレンダリングにより API が2回呼ばれる問題を確認できます。
- ブラウザコンソール（F12）で API 呼び出しログを確認
- サーバーコンソールでも同じログが表示されます

### 解決策1：PersistentComponentState (`/solution1`) ⭐⭐⭐ 推奨
データを永続化してプレレンダリングフェーズとインタラクティブフェーズ間で共有します。
- **利点**：SEO に有利（初期 HTML にデータが含まれる）、推奨アプローチ
- **欠点**：実装がやや複雑

### 解決策2：プレレンダリング無効化 (`/solution2`) ⭐⭐
プレレンダリングを無効化して API 呼び出しを1回に抑制します。
- **利点**：実装がシンプル
- **欠点**：SEO の利点を失う、**子コンポーネントでは無効**（親の rendermode を継承するため）

### 解決策3：OnAfterRenderAsync (`/solution3`) ⭐ 限定的
`OnAfterRenderAsync` でデータを取得して API 呼び出しを1回に抑制します。
- **利点**：実装がシンプル
- **欠点**：初期 HTML にデータが含まれない（SEO に不利）

### 比較ページ (`/comparison`)
全アプローチを1つのページで同時表示して動作を比較できます。

**重要な制限事項**：
- 子コンポーネントは親ページの rendermode を継承するため、Solution2（プレレンダリング無効化）も2回実行されます
- 真の動作は各個別ページ（`/solution2` など）で確認してください

## プロジェクト構造

```
BlazorPrerenderingSample/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor       # メインレイアウト
│   │   └── NavMenu.razor          # ナビゲーションメニュー
│   ├── Pages/
│   │   ├── Home.razor             # ホームページ
│   │   ├── Problem.razor          # 問題再現ページ
│   │   ├── Solution1.razor        # 解決策1
│   │   ├── Solution2.razor        # 解決策2
│   │   ├── Solution3.razor        # 解決策3
│   │   └── Comparison.razor       # 比較ページ
│   └── Shared/
│       ├── ProblemComponent.razor         # 問題デモ用コンポーネント
│       ├── Solution1Component.razor       # 解決策1デモ用コンポーネント
│       ├── Solution2Component.razor       # 解決策2デモ用コンポーネント
│       ├── Solution3Component.razor       # 解決策3デモ用コンポーネント
│       └── TodoListDisplay.razor          # Todo リスト表示コンポーネント
├── Models/
│   └── Todo.cs                    # Todo モデル
├── Services/
│   ├── ITodoService.cs            # Todo サービスインターフェース
│   └── TodoService.cs             # Todo サービス実装（2秒の遅延あり）
└── Program.cs                     # アプリケーションエントリーポイント
```

## 確認方法

1. 各ページを開いた際の **ブラウザ開発者ツールのコンソール**（F12）を確認してください
2. **サーバー側のコンソール出力**も確認できます（Visual Studio または `dotnet run` の実行ターミナル）
3. API 呼び出しには **2秒の遅延** が設定されているため、動作がわかりやすくなっています

## 推奨アプローチ

一般的には **解決策1（PersistentComponentState）** を使用することを推奨します：
- ✅ SEO に有利（初期 HTML にデータが含まれる）
- ✅ パフォーマンスが良い（プレレンダリングの利点を活かせる）
- ✅ 子コンポーネントでも使用可能

## 参考リンク

- [Blazor の概要 | Microsoft Learn](https://learn.microsoft.com/ja-jp/aspnet/core/blazor/)
- [ASP.NET Core Blazor のレンダリング モード | Microsoft Learn](https://learn.microsoft.com/ja-jp/aspnet/core/blazor/components/render-modes)
- [Blazor のコンポーネント状態の永続化 | Microsoft Learn](https://learn.microsoft.com/ja-jp/aspnet/core/blazor/components/prerendering-and-integration)

## ライセンス

このプロジェクトは教育目的のサンプルです。自由にご利用ください。
