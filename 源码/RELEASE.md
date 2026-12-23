Mini PDF 0.12.9 修复了放大后移动页面、反向滚动和快速拖动滚动条时容易闪白的问题。高清内容还没到时，先显示同一页对应位置的预览。直接跳到未缓存的远页时，滚动条会立即跟手移动，画面、页码和鼠标定位一起切换。

Mini PDF now preloads nearby content in both directions and keeps a same-page preview behind newly exposed tiles. Dragging to a distant page allows up to 120 ms for its first raster before displaying the new viewport. On very slow pages the renderer may still need more time. The viewer keeps the existing 64 MiB canvas cache and renders the final image at native resolution.

65 zoom and scrolling checks and 30 rendering checks passed locally. Coverage includes hand panning at 350%, rapid thumb reversals, page hit-testing, high zoom, pixel equality at four rotations and worker recovery.
